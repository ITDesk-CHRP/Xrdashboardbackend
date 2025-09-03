using Vrms.Common.Error.Result;

namespace Vrms.Common.Helper.Helper;

public class ErrorHelper
{
    public Result<string> CreateErrorResult(string code, string message)
    {
        var errorDetails = new List<ResponseDetails>
        {
            new() { Code = code, Message = message }
        };
        return new Result<string>(code, "ERROR", errorDetails);
    }
}