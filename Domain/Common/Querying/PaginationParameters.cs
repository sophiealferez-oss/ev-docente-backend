namespace Domain.Common.Querying;

public class PaginationParameters
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public string? Sort { get; set; }
    public string? Filter { get; set; }
}
