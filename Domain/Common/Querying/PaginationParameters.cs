namespace Domain.Common.Querying;

public class PaginationParameters
{
    private const int MaxPageSize = 100;
    private const int DefaultPageSize = 10;
    private const int MinPage = 1;

    private int _page = MinPage;
    private int _pageSize = DefaultPageSize;

    public int Page
    {
        get => _page;
        set => _page = Math.Max(MinPage, value);
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }

    public string? Sort { get; set; }
    public string? Filter { get; set; }
}
