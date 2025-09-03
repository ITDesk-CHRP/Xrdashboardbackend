using System.Reflection;
using FluentValidation;
using HashidsCore.NET;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Vrms.Common.Error.Beahaviors;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Application.Services;

namespace Vrms.Customer.Application.Extensisons;

public static class ServiceExtentions
{
    public static void AddApplication(this IServiceCollection services)
    {
        // Register Application Health Checks
        services.AddHealthChecks()
            .AddCheck<ApplicationHealthCheck>("NetWebApiTemplate API");
        // Register Hash ids service that allows you to hash ids like youtube
        services.AddSingleton<IHashids>(_ => new Hashids("salt", 11));
        //Register Mediar
        services.AddMediatR(conf => conf.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
        //Register Of Automapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        //Registration of fulent validation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        //services.AddScoped<TenantDatabaseService>();
        // services.AddSingleton<ICacheService, MemoryCacheService>();
        //services.AddTransient<IFileService, FileService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IIdentityJwtService, IdentityJwtService>();
        services.AddScoped<ISystemSessionService, SystemSessionService>();
        //Pipeline
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviors<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        services.AddSingleton(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));
        services.AddSingleton(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
    }
}