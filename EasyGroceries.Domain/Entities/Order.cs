using System.Collections.Generic;

namespace EasyGroceries.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public decimal Total { get; set; }
    public bool HasLoyaltyMembership { get; set; }
    public ShippingInfo? ShippingInfo { get; set; }
    public List<OrderLine> Lines { get; set; } = new List<OrderLine>();
}
