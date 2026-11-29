using Ecommerce.Common.Configuration;
using Ecommerce.DataAccess.Interfaces;
using Ecommerce.Domain.Dtos;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Microsoft.Extensions.Options;

namespace Ecommerce.Web.Services;

public class CheckoutService
{
    private readonly ICheckoutManager _checkout;
    private readonly IOrderManager _orders;
    private readonly CartService _cart;
    private readonly StoreOptions _store;

    public CheckoutService(ICheckoutManager checkout, IOrderManager orders, CartService cart, IOptions<StoreOptions> store)
    {
        _checkout = checkout;
        _orders = orders;
        _cart = cart;
        _store = store.Value;
    }

    public decimal ShippingFor(decimal subtotal, string city) => _checkout.ShippingFor(subtotal, city);

    public async Task<(Order? Order, string? Error)> PlaceOrderAsync(Customer customer, CheckoutForm form)
    {
        var result = await _checkout.PlaceOrderAsync(customer, form, _cart.GetLines());
        if (result.Order is not null)
            _cart.Clear();
        return result;
    }

    public Task<Order?> GetOrderAsync(int orderId) => _orders.GetOrderAsync(orderId);

    public Task<Order?> GetOrderAsync(string orderNumber) => _orders.GetOrderAsync(orderNumber);

    public Task<Order?> GetOrderWithDetailsAsync(int orderId) => _orders.GetOrderWithDetailsAsync(orderId);

    public Task AddStatusAsync(Order order, OrderStatus status, string? note, string updatedBy) =>
        _orders.AddStatusAsync(order, status, note, updatedBy);
}
