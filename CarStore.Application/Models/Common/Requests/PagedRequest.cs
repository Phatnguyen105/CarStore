namespace CarStore.Application.Models.Common.Requests;

public sealed class PagedRequest
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;
    private int _pageNumber = 1;
    private int _pageSize = DefaultPageSize;

    public int PageNumber
    {
        get => _pageNumber;
        set => _pageNumber = value <= 0 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value <= 0 ? DefaultPageSize : Math.Min(value, MaxPageSize);
    }
}
