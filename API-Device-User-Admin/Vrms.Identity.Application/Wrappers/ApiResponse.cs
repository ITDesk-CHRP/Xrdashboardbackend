namespace Vrms.Identity.Application.Wrappers
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<string> Errors { get; set; }
        public ErrorType? ErrorType { get; set; }

        public ApiResponse() { }

        public ApiResponse(T data, string message = null)
        {
            Success = true;
            Message = message ?? "Request successful";
            Data = data;
            Errors = null;
            ErrorType = null;
        }

        public ApiResponse(List<string> errors, ErrorType errorType, string message = null)
        {
            Success = false;
            Message = message ?? "Request failed";
            Errors = errors;
            ErrorType = errorType;
            Data = default;
        }
    }
    public enum ErrorType
    {
        NotFound,
        ValidationError,
        Unauthorized,
        Forbidden,
        Conflict,
        InternalServerError,
        ServiceUnavailable
    }
}
