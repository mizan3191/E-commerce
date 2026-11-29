using Ecommerce.Domain.Dtos;
using Ecommerce.Domain.Entities;

namespace Ecommerce.DataAccess.Interfaces;

public interface ICheckoutManager
{
    decimal ShippingFor(decimal subtotal, string city);
    Task<(Order? Order, string? Error)> PlaceOrderAsync(Customer customer, CheckoutForm form, IReadOnlyCollection<CartLine> cartLines);
}
