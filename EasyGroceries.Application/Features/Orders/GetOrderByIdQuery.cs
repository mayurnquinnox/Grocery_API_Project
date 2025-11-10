using MediatR;
using EasyGroceries.Application.DTOs;

namespace EasyGroceries.Application.Features.Orders;

public record GetOrderByIdQuery(int Id) : IRequest<OrderDto?>;
