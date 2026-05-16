namespace Ambev.DeveloperEvaluation.Common.Models;

public class PaginatedList<T>
{
    public IEnumerable<T> Items { get; }
    public int Total { get; }
    public int Page { get; }
    public int PageSize { get; }

    public PaginatedList(IEnumerable<T> items, int total, int page, int pageSize)
    {
        Items = items;
        Total = total;
        Page = page;
        PageSize = pageSize;
    }
}
