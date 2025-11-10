using MediatR;
using EasyGroceries.Application.DTOs;
using System.Collections.Generic;

namespace EasyGroceries.Application.Features.Orders;

public record GetOrdersQuery(int PageNumber = 1, int PageSize = 10) : IRequest<PaginationResponse<OrderDto>>;
