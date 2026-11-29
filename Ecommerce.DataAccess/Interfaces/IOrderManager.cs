using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.DataAccess.Interfaces;

public interface IOrderManager
{
    Task<Order?> GetOrderAsync(int orderId);
    Task<Order?> GetOrderAsync(string orderNumber);
    Task<Order?> GetOrderWithDetailsAsync(int orderId);
    Task AddStatusAsync(Order order, OrderStatus status, string? note, string updatedBy);
}
