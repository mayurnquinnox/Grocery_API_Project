using System;
using System.Collections.Generic;

namespace EasyGroceries.Application.DTOs;

public record OrderLineDto(int Id, int ProductId, int Quantity);

public record ShippingInfoDto(int Id, string AddressLine, string City, string Postcode, string Phone);

public record OrderDto(int Id, int CustomerId, DateTime CreatedAt, decimal Total, bool HasLoyaltyMembership, ShippingInfoDto? ShippingInfo, System.Collections.Generic.List<OrderLineDto> Lines);
