using System.Net;
using Newtonsoft.Json;
using Vrms.Common.Error.Result;

namespace Vrms.Identity.Api.Middlewares;

public class ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
{
    private readonly ILogger<ErrorHandlerMiddleware> _logger = logger;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // ErrorType errorType;
        //
        // switch (exception)
        // {
        //     case NotFoundException:
        //         errorType = ErrorType.NotFound;
        //         break;
        //     case UnauthorizedAccessException:
        //         errorType = ErrorType.Unauthorized;
        //         break;
        //     default:
        //         errorType = ErrorType.InternalServerError;
        //         break;
        // }

        //var apiResponse = ApiResponseHelper.Failure<object>(new List<string> { exception.Message }, errorType);
        _logger.LogError(exception, exception.Message);

        var errorResponse = new Result("INTERNAL_SERVER_ERROR", "High", new List<ResponseDetails>
        {
            new() { Code = "INTERNAL_SERVER_ERROR", Message = exception.Message }
        });
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        return context.Response.WriteAsync(JsonConvert.SerializeObject(errorResponse));
    }
}