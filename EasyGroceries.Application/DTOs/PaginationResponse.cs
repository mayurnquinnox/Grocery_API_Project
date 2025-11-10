namespace EasyGroceries.Application.DTOs;

public record PaginationMetadata(
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages,
    bool HasNextPage = false,
    bool HasPreviousPage = false);

public record PaginationResponse<T>(System.Collections.Generic.List<T> Data, PaginationMetadata Pagination);
