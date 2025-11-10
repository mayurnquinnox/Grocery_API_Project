using MediatR;
using EasyGroceries.Application.DTOs;

namespace EasyGroceries.Application.Features.Products;

public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;
