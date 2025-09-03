using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Vrms.Customer.Api.Middlewares;

public class RequestResponseLoggerMiddleware(
    RequestDelegate next,
    IOptions<RequestResponseLoggerOption> options,
    IRequestResponseLogger logger)
{
    private readonly RequestResponseLoggerOption _options = options.Value;

    public async Task InvokeAsync(HttpContext httpContext, IRequestResponseLogModelCreator logCreator)
    {
        var log = logCreator.LogModel;
        // Middleware is enabled only when the EnableRequestResponseLogging config value is set.
        if (_options == null || _options.IsEnabled)
            //if (_options == null || !_options.IsEnabled)
        {
            await next(httpContext);
            return;
        }

        log.RequestDateTimeUtc = DateTime.UtcNow;
        var request = httpContext.Request;

        /*log*/
        log.LogId = Guid.NewGuid().ToString();
        log.TraceId = httpContext.TraceIdentifier;
        var ip = request.HttpContext.Connection.RemoteIpAddress;
        log.ClientIp = ip == null ? null : ip.ToString();
        log.Node = _options.Name;

        /*request*/
        log.RequestMethod = request.Method;
        log.RequestPath = request.Path;
        log.RequestQuery = request.QueryString.ToString();
        log.RequestQueries = FormatQueries(request.QueryString.ToString());
        log.RequestHeaders = FormatHeaders(request.Headers);
        log.RequestBody = await ReadBodyFromRequest(request);
        log.RequestScheme = request.Scheme;
        log.RequestHost = request.Host.ToString();
        log.RequestContentType = request.ContentType;

        // Temporarily replace the HttpResponseStream, which is a write-only stream, with a MemoryStream to capture it's value in-flight.
        var response = httpContext.Response;
        var originalResponseBody = response.Body;
        using var newResponseBody = new MemoryStream();
        response.Body = newResponseBody;

        // Call the next middleware in the pipeline
        try
        {
            await next(httpContext);
        }
        catch (Exception exception)
        {
            /*exception: but was not managed at app.UseExceptionHandler() or by any middleware*/
            LogError(log, exception);
        }

        newResponseBody.Seek(0, SeekOrigin.Begin);
        var responseBodyText = await new StreamReader(response.Body).ReadToEndAsync();

        newResponseBody.Seek(0, SeekOrigin.Begin);
        await newResponseBody.CopyToAsync(originalResponseBody);

        /*response*/
        log.ResponseContentType = response.ContentType;
        log.ResponseStatus = response.StatusCode.ToString();
        log.ResponseHeaders = FormatHeaders(response.Headers);
        log.ResponseBody = responseBodyText;
        log.ResponseDateTimeUtc = DateTime.UtcNow;


        /*exception: but was managed at app.UseExceptionHandler() or by any middleware*/
        var contextFeature = httpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (contextFeature != null && contextFeature.Error != null)
        {
            var exception = contextFeature.Error;
            LogError(log, exception);
        }

        var jsonString = logCreator.LogString(); /*log json*/
        logger.Log(logCreator);
    }

    private void LogError(RequestResponseLogModel log, Exception exception)
    {
        log.ExceptionMessage = exception.Message;
        log.ExceptionStackTrace = exception.StackTrace;
    }

    private Dictionary<string, string> FormatHeaders(IHeaderDictionary headers)
    {
        var pairs = new Dictionary<string, string>();
        foreach (var header in headers) pairs.Add(header.Key, header.Value);
        return pairs;
    }

    private List<KeyValuePair<string, string>> FormatQueries(string queryString)
    {
        var pairs = new List<KeyValuePair<string, string>>();
        string key, value;
        foreach (var query in queryString.TrimStart('?').Split("&"))
        {
            var items = query.Split("=");
            key = items.Count() >= 1 ? items[0] : string.Empty;
            value = items.Count() >= 2 ? items[1] : string.Empty;
            if (!string.IsNullOrEmpty(key)) pairs.Add(new KeyValuePair<string, string>(key, value));
        }

        return pairs;
    }

    private async Task<string> ReadBodyFromRequest(HttpRequest request)
    {
        // Ensure the request's body can be read multiple times (for the next middlewares in the pipeline).
        request.EnableBuffering();
        using var streamReader = new StreamReader(request.Body, leaveOpen: true);
        var requestBody = await streamReader.ReadToEndAsync();
        // Reset the request's body stream position for next middleware in the pipeline.
        request.Body.Position = 0;
        return requestBody;
    }
}

public class RequestResponseLoggerOption
{
    public bool IsEnabled { get; set; }
    public string Name { get; set; }
    public string DateTimeFormat { get; set; }
}

public class RequestResponseLogModel
{
    public RequestResponseLogModel()
    {
        LogId = Guid.NewGuid().ToString();
    }

    public string LogId { get; set; } /*Guid.NewGuid().ToString()*/
    public string Node { get; set; } /*project name*/
    public string ClientIp { get; set; }
    public string TraceId { get; set; } /*HttpContext TraceIdentifier*/


    public DateTime? RequestDateTimeUtc { get; set; }
    public DateTime? RequestDateTimeUtcActionLevel { get; set; }
    public string RequestPath { get; set; }
    public string RequestQuery { get; set; }
    public List<KeyValuePair<string, string>> RequestQueries { get; set; }
    public string RequestMethod { get; set; }
    public string RequestScheme { get; set; }
    public string RequestHost { get; set; }
    public Dictionary<string, string> RequestHeaders { get; set; }
    public string RequestBody { get; set; }
    public string RequestContentType { get; set; }


    public DateTime? ResponseDateTimeUtc { get; set; }
    public DateTime? ResponseDateTimeUtcActionLevel { get; set; }
    public string ResponseStatus { get; set; }
    public Dictionary<string, string> ResponseHeaders { get; set; }
    public string ResponseBody { get; set; }
    public string ResponseContentType { get; set; }


    public bool? IsExceptionActionLevel { get; set; }
    public string ExceptionMessage { get; set; }
    public string ExceptionStackTrace { get; set; }
}

public interface IRequestResponseLogModelCreator
{
    RequestResponseLogModel LogModel { get; }
    string LogString();
}

public interface IRequestResponseLogger
{
    void Log(IRequestResponseLogModelCreator logCreator);
}

public class RequestResponseLogModelCreator : IRequestResponseLogModelCreator
{
    public RequestResponseLogModelCreator()
    {
        LogModel = new RequestResponseLogModel();
    }

    public RequestResponseLogModel LogModel { get; }

    public string LogString()
    {
        var jsonString = JsonConvert.SerializeObject(LogModel);
        return jsonString;
    }
}

public class RequestResponseLogger : IRequestResponseLogger
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<RequestResponseLogger> _logger;

    public RequestResponseLogger(ILogger<RequestResponseLogger> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public void Log(IRequestResponseLogModelCreator logCreator)
    {
        var _LogFilePath = _configuration.GetValue<string>("LogFile");
        var obj = Guid.NewGuid();
        //string _FileName = "C:\\SoftLog\\"+System.DateTime.Now.Date.ToString() + "" + System.DateTime.Now.Month.ToString() + "" + System.DateTime.Now.Year.ToString() + "" + System.DateTime.Now.Hour.ToString() + "" + System.DateTime.Now.Minute.ToString() + "" + System.DateTime.Now.Second.ToString() + "" + System.DateTime.Now.Millisecond.ToString() + obj.ToString()+".txt";
        var _FileName = _LogFilePath + DateTime.Now.Minute + "" + DateTime.Now.Second + "" + DateTime.Now.Millisecond +
                        obj + ".txt";

        File.WriteAllText(_FileName, logCreator.LogString());

        //_logger.LogTrace(jsonString);
        //_logger.LogInformation(jsonString);
        //_logger.LogWarning(jsonString);
        //  _logger.LogCritical(logCreator.LogString());
    }
}