namespace MFS.SharedKernel.Application;

public record PagedQuery(int Page = 1, int PageSize = 20, string? Search = null);

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;

    public static PagedResult<T> Empty(int page = 1, int pageSize = 20) =>
        new([], 0, page, pageSize);
}
