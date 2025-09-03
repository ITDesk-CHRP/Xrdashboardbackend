using System.IO.Compression;
using System.Reflection;
using System.Text;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using AspNetCoreRateLimit;
using Exceptionless;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerGen;
using Vrms.Common.Models.Other;
using Vrms.Licence.Api.Middlewares;
using Vrms.Licence.Api.Services;
using Vrms.Licence.Api.Swagger;
using Vrms.Licence.Application.Extensisons;
using Vrms.Licence.Infrastructure.Extensions;
using Vrms.Licence.Infrastructure.Persistence.Configuration;

var builder = WebApplication.CreateBuilder(args);

var logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger);
builder.WebHost.UseSentry(o =>
{
    // A DSN is required.  You can set it here, or in configuration, or in an environment variable.
    o.Dsn = "https://8ee8baea115f8c817b40f720d0a6dbda@o4507583668027392.ingest.us.sentry.io/4507583669862400";

    // Enable Sentry performance monitoring
    o.TracesSampleRate = 1.0;
    o.ProfilesSampleRate = 1.0;

#if DEBUG
    // Log debug information about the Sentry SDK
    o.Debug = true;
#endif
});

// loading appsettings.json based on environment configurations
var env = builder.Environment;

builder.Configuration.AddJsonFile("appsettings.json", true, true)
    .AddJsonFile("appsettings.Local.json", true, true)
    .AddJsonFile($"appsettings.{env.EnvironmentName}.json", true, true);

// apply user secrets when running on local environment
if (env.EnvironmentName == "Local")
{
    var appAssembly = Assembly.Load(new AssemblyName(env.ApplicationName));
    if (appAssembly != null) builder.Configuration.AddUserSecrets(appAssembly, true);
}

// add environment variables
builder.Configuration.AddEnvironmentVariables();

// apply commandline arguments
if (args != null) builder.Configuration.AddCommandLine(args);

// builder.WebHost.UseSentry(options =>
// {
//     // Performance monitoring
//     // Set sample rate: capture % of transactions
//     options.TracesSampleRate = env.IsProduction() ? 0.2 : 1.0;
// });


//-- Add services to the container.
// needed to load configurations from appsettings.json
builder.Services.AddOptions();

// needed to store rate limit counters and ip rules
builder.Services.AddMemoryCache();

// load general configuration from appsettings.json
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));

// inject counter and rules stores
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();

// configuration (resolvers, counter key builders)
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
builder.Services.AddMemoryCache();
builder.Services.AddLazyCache();

// client IP resolvers use it
builder.Services.AddHttpContextAccessor();
builder.Services.AddExceptionless();

// Register Current User Service
// Register IHttpContextAccessor to access request context
// Add library project reference
builder.Services.AddApplication();

builder.Services.AddPersistence(builder.Configuration);
builder.Services.Configure<IdentityDatabaseConnection>(
    builder.Configuration.GetSection("MongoConnection"));


builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
var swaggerDocOptions = new SwaggerDocOptions();
builder.Configuration.GetSection(nameof(SwaggerDocOptions)).Bind(swaggerDocOptions);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<BrotliCompressionProviderOptions>(options => { options.Level = CompressionLevel.Fastest; });

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.SmallestSize;
});
builder.Services.AddOptions<SwaggerGenOptions>()
    .Configure<IApiVersionDescriptionProvider>((swagger, service) =>
    {
        foreach (var description in service.ApiVersionDescriptions)
            swagger.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Title = swaggerDocOptions.Title,
                Version = description.ApiVersion.ToString(),
                Description = swaggerDocOptions.Description,
                TermsOfService = new Uri("https://github.com"),
                Contact = new OpenApiContact
                {
                    Name = swaggerDocOptions.Organization,
                    Email = swaggerDocOptions.Email
                },
                License = new OpenApiLicense
                {
                    Name = "MIT",
                    Url = new Uri("https://github.com/")
                }
            });

        var security = new Dictionary<string, IEnumerable<string>>
        {
            { "Bearer", Array.Empty<string>() }
        };

        swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT authorization header using the Bearer scheme.",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        //swagger.OperationFilter<AuthorizeCheckOperationFilter>();

        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        swagger.IncludeXmlComments(xmlPath);
    });

// Register API Exception Filter
// builder.Services.AddControllersWithViews(options =>
//     options.Filters.Add<ApiExceptionFilterAttribute>());

// Configure HTTP Strict Transport Security Protocol (HSTS)
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(1);
});

// Register and configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        options =>
        {
            //options.WithOrigins(builder.Configuration.GetSection("Cors:Origins")
            //.Get<string[]>() ?? Array.Empty<string>())
            //.WithMethods("OPTIONS", "GET", "POST", "PUT", "DELETE")
            //.AllowCredentials();
            options.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });

    options.AddPolicy("CorsPolicyAny",
        options =>
        {
            options.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

// Register and configure API versioning
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
var jwtOptions = builder.Configuration.GetSection("JwtOptions").Get<JwtOptions>();
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtOptions.Key))
        };
    });
// builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//     .AddJwtBearer(options =>
//     {
//         options.TokenValidationParameters = new TokenValidationParameters
//         {
//             ValidateIssuer = true,
//             ValidateAudience = true,
//             ValidateLifetime = true,
//             ValidateIssuerSigningKey = true,
//             ValidIssuer = builder.Configuration["Jwt:Issuer"],
//             ValidAudience = builder.Configuration["Jwt:Audience"],
//             IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
//             RoleClaimType = ClaimTypes.Role
//             // ValidateIssuerSigningKey = jwtOptions.ValidateIssuerSigningKey,
//             // IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
//             // ValidateIssuer = jwtOptions.ValidateIssuer,
//             // ValidIssuer = jwtOptions.Issuer,
//             // ValidateAudience = jwtOptions.ValidateAudience,
//             // ValidAudience = jwtOptions.Audience,
//             // RequireExpirationTime = jwtOptions.RequireExpirationTime,
//             // ValidateLifetime = jwtOptions.ValidateLifetime,
//             // ClockSkew = TimeSpan.Zero // You can also handle expiration time like this
//         };
//     });
// Register and configure APi versioning explorer


//-- Configure the HTTP request pipeline
var app = builder.Build();
// if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local") || app.Environment.IsEnvironment("Test"))
// {
app.UseSwagger();
app.UseSwaggerUI();
// }
// else
// {
// // Enable HTTP Strict Transport Security Protocol (HSTS)
//     app.UseHsts();
// }

// Enable NWebSec Security Response Headers
app.UseXContentTypeOptions();
app.UseXfo(options => options.SameOrigin());
app.UseXXssProtection(options => options.EnabledWithBlockMode());
app.UseReferrerPolicy(options => options.NoReferrerWhenDowngrade());

// Feature-Policy security Header
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("Feature-Policy", "geolocation 'none'; midi 'none';");
    await next.Invoke();
});

// Apply pending database migrations


// Enable IP Rate Limiting Middleware
app.UseIpRateLimiting();


app.UseRouting();

// #if Sentry
// // Enable automatic tracing
// app.UseSentryTracing();
// #endif
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "Uploads")),
    RequestPath = "/Resources"
});
app.UseCors(builder.Configuration.GetValue<string>("Cors:Policy") ?? string.Empty);

app.UseAuthentication();
app.UseAuthorization();

// Configure custom healthcheck endpoint
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = HealthCheckResponseWriter.WriterHealthCheckResponse,
    AllowCachingResponses = false
});
app.UseMiddleware<ErrorHandlerMiddleware>();
app.MapControllers();
app.UseExceptionless();
app.Run();