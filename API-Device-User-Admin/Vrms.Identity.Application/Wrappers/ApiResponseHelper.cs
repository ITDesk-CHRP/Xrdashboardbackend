namespace Vrms.Identity.Application.Wrappers;

public static class ApiResponseHelper
{
    public static ApiResponse<T> Success<T>(T data, string message = null)
    {
        return new ApiResponse<T>(data, message);
    }

    public static ApiResponse<T> Failure<T>(List<string> errors, ErrorType errorType, string message = null)
    {
        return new ApiResponse<T>(errors, errorType, message);
    }
}
