namespace TodoListApp.WebApi.Helpers;

public static class PaginationHelper
{
    public static (int ValidPageNumber, int ValidPageSize) GetValidPagination(int pageNumber, int pageSize)
    {
        int validPageNumber = pageNumber < 1 ? 1 : pageNumber;

        int validPageSize = pageSize;
        int maxPageSize = 50;
        int defaultPageSize = 10;

        if (validPageSize < 1)
        {
            validPageSize = defaultPageSize;
        }
        else if (validPageSize > maxPageSize)
        {
            validPageSize = maxPageSize;
        }

        return (validPageNumber, validPageSize);
    }
}
