using MediatR;
using EasyGroceries.Application.DTOs;

namespace EasyGroceries.Application.Features.Products;

public record GetProductsQuery(int PageNumber = 1, int PageSize = 10) : IRequest<PaginationResponse<ProductDto>>;
