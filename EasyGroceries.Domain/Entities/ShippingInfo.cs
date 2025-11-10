namespace EasyGroceries.Domain.Entities;

public class ShippingInfo
{
    public int Id { get; set; }
    public string Recipient { get; set; } = default!;
    public string AddressLine { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Postcode { get; set; } = default!;
    public string Phone { get; set; } = default!;
}
