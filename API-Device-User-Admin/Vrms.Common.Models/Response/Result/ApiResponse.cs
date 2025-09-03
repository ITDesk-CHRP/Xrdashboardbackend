namespace Vrms.Common.Models.Response.Result;

public class ApiResponse<T>
{
    public bool Succeed { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
    public List<T> Errors { get; set; }
    public Paging Paging { get; set; }
    public string Status { get; set; }
    public string Heading { get; set; }
}

public class Paging
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalRecord { get; set; }
    public int PageCount { get; set; }
}