namespace Vrms.Common.Error.Result;
public class ResponseDetails
{
    public string Code { get; set; }
    public string Message { get; set; }
}

public class PaginationInfo
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
}
// public class SuccessResponse
// {
// public string Code { get; set; }
// public string Message { get; set; }
// }
//

public class Result
{
    // Constructor for failure
    public Result(string responseCode, string reponseSeverity, List<ResponseDetails> responseDetails,
        string status = "ERROR")
    {
        IsSuccess = false;
        ResponseCode = responseCode;
        ResponseSeverity = reponseSeverity;
        ResponseDetails = responseDetails;
        Status = status;
    }

    // Constructor for success without data
    public Result(List<ResponseDetails> responseDetail, string status = "SUCCESS")
    {
        IsSuccess = true;
        Status = status;
        ResponseDetails = responseDetail;
    }

    // Empty constructor for success
    public Result()
    {
        IsSuccess = true;
        Status = "SUCCESS";
    }

    public bool IsSuccess { get; set; }
    public string Status { get; set; }
    public string ResponseCode { get; set; }
    public string ResponseSeverity { get; set; }
    public List<ResponseDetails> ResponseDetails { get; set; }
    public string? ResponseMessages { get; set; } // For success messages without data

    public static Result Failure(IEnumerable<string> errors, string errorCode = "VALIDATIN_ERROR",
        string errorSeverity = "HIGH")
    {
        var errorDetails = errors.Select(e => new ResponseDetails { Message = e }).ToList();
        return new Result(errorCode, errorSeverity, errorDetails);
    }
}

public class Result<T> : Result
{
    // Success constructor with data and pagination
    public Result(T data, PaginationInfo? pagination = null, string status = "SUCCESS", string responseCode = "200",
        string responseMessages = "SUCCESS")
    {
        IsSuccess = true;
        Data = data;
        Status = status;
        Pagination = pagination;
        ResponseMessages = responseMessages;
    }

    public Result(T data, string status = "SUCCESS", string responseMessages = "SUCCESS")
    {
        IsSuccess = true;
        Data = data;
        Status = status;
        ResponseCode = "200";
        ResponseMessages = responseMessages;
    }

    // Failure constructor
    public Result(string errorCode, string errorSeverity, List<ResponseDetails> responseDetail, string status = "ERROR")
        : base(errorCode, errorSeverity, responseDetail, status)
    {
        Data = default; // No data in error case
    }

    public Result(T pagedResult, PaginationInfo paginationInfo)
    {
        IsSuccess = true;
        Data = pagedResult;
        Status = "SUCESS";
        Pagination = paginationInfo;
    }

    public T Data { get; set; }

    public PaginationInfo? Pagination { get; set; }

    // Static Success Method
    public static Result<T> Success(T data, PaginationInfo? pagination = null)
    {
        return new Result<T>(data, pagination);
    }

    // Static Failure Method
    public static Result<T> Failure(string responseCode, string responseSeverity, List<ResponseDetails> reponseDetail)
    {
        return new Result<T>(responseCode, responseSeverity, reponseDetail);
    }

    public static Result<T> Failure(IEnumerable<string> errors, string responseCode = "ValidationError",
        string responseSeverity = "High")
    {
        var responseDetail = errors.Select(e => new ResponseDetails { Message = e }).ToList();
        return new Result<T>(responseCode, responseSeverity, responseDetail);
    }
}