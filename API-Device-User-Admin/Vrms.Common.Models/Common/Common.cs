namespace Vrms.Common.Models.Common;

public class TableRequest
{
    public string? SearchColumn { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public class TableSearchColoum
{
    public string? matchColumn { get; set; }

    public string? matchValue { get; set; }
    public string? matchMode { get; set; }
}

public class TableSearch
{
    public List<TableSearchColoum>? tableSearchColoums { get; set; }
}

public class DashboardRequest
{
    public string? RequestId { get; set; }
    public string? UserId { get; set; }
    public string? SessionId { get; set; }
}