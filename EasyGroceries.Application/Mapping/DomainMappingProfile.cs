using AutoMapper;
using EasyGroceries.Domain.Entities;
using EasyGroceries.Application.DTOs;
using EasyGroceries.Application.Features.Orders;

namespace EasyGroceries.Application.Mapping;

public class DomainMappingProfile : Profile
{
    public DomainMappingProfile()
    {
        // Domain -> DTO
        CreateMap<Order, OrderDto>();
        CreateMap<OrderLine, OrderLineDto>();
        CreateMap<ShippingInfo, ShippingInfoDto>();
        CreateMap<Product, ProductDto>();

        // DTO -> Domain (for creates/commands)
        CreateMap<OrderCreateDto, Order>()
            .ForMember(dest => dest.Lines, opt => opt.MapFrom(src => src.Lines));
        CreateMap<OrderLineCreateDto, OrderLine>();
    }
}
