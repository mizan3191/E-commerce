using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Dtos;

public class CheckoutForm
{
    public string RecipientName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string AddressLine { get; set; } = "";
    public string City { get; set; } = "";
    public string Area { get; set; } = "";
    public string? PostalCode { get; set; }
    public string? Note { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Bkash;
    public bool SaveAddress { get; set; } = true;

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(RecipientName)) return "Please enter the recipient name.";
        if (string.IsNullOrWhiteSpace(Phone) || Phone.Trim().Length < 11) return "Please enter a valid phone number.";
        if (string.IsNullOrWhiteSpace(AddressLine)) return "Please enter the delivery address.";
        if (string.IsNullOrWhiteSpace(City)) return "Please enter the city or district.";
        return null;
    }
}
