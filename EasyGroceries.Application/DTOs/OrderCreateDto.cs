using System.Collections.Generic;

namespace EasyGroceries.Application.DTOs;

public record OrderLineCreateDto(int ProductId, int Quantity);

public record OrderCreateDto(int CustomerId, List<OrderLineCreateDto> Lines, bool BuyLoyaltyMembership, string Recipient, string AddressLine, string City, string Postcode, string Phone);
