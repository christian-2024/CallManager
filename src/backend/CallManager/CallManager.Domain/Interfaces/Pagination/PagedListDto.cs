namespace CallManager.Domain.Interfaces.Pagination;

public class PagedListDto<T> : List<T>
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    public PagedListDto(IEnumerable<T> items, int pageNumber, int pageSize, int count)
    {
        CurrentPage = pageNumber;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        PageSize = pageSize;
        TotalCount = count;

        AddRange(items);
    }

    public PagedListDto(IEnumerable<T> items, int currentPage, int totalPages, int pageSize, int totalCount)
    {
        CurrentPage = currentPage;
        TotalPages = totalPages;
        PageSize = pageSize;
        TotalCount = totalCount;

        AddRange(items);
    }
}