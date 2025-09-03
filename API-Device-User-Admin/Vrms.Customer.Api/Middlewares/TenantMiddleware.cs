namespace Vrms.Customer.Api.Middlewares;

public class TenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // Extract tenantId and apiKey from headers
        if (context.Request.Headers.TryGetValue("tenantId", out var tenantId) &&
            context.Request.Headers.TryGetValue("apiKey", out var apiKey))
        {
            context.Items["TenantId"] = tenantId.ToString();
            context.Items["ApiKey"] = apiKey.ToString();
        }

        await next(context);
    }
}
// public static class TenantMiddlewareExtensions
// {
//     public static IApplicationBuilder UseTenantMiddleware(this IApplicationBuilder builder)
//     {
//         return builder.UseMiddleware<TenantMiddleware>();
//     }
// }
