using MediatR;
using EasyGroceries.Application.DTOs;

namespace EasyGroceries.Application.Features.Orders;

public record CreateOrderCommand(OrderCreateDto Order) : IRequest<int>;
