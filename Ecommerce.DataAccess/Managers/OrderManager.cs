using Ecommerce.DataAccess.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.DataAccess.Managers;

public class OrderManager : IOrderManager
{
    private readonly AppDbContext _db;

    public OrderManager(AppDbContext db) => _db = db;

    public Task<Order?> GetOrderAsync(int orderId) => GetOrderQuery()
        .FirstOrDefaultAsync(o => o.Id == orderId);

    public Task<Order?> GetOrderAsync(string orderNumber) => GetOrderQuery()
        .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

    public Task<Order?> GetOrderWithDetailsAsync(int orderId) => GetOrderAsync(orderId);

    public async Task AddStatusAsync(Order order, OrderStatus status, string? note, string updatedBy)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var restock = false;

        if (order.Status == OrderStatus.Cancelled)
        {
            if (status == OrderStatus.Cancelled)
                return;

            throw new InvalidOperationException("Cancelled orders cannot be reopened.");
        }

        if (status == OrderStatus.Cancelled
            && order.Status is OrderStatus.Shipped or OrderStatus.OutForDelivery or OrderStatus.Delivered)
        {
            throw new InvalidOperationException("Shipped or delivered orders cannot be cancelled.");
        }

        if (status == OrderStatus.Cancelled)
        {
            var claimed = await _db.Orders
                .Where(o => o.Id == order.Id && o.Status != OrderStatus.Cancelled && !o.StockRestored)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(o => o.Status, OrderStatus.Cancelled)
                    .SetProperty(o => o.StockRestored, true)
                    .SetProperty(o => o.UpdatedAt, now));

            if (claimed == 1)
            {
                order.Status = OrderStatus.Cancelled;
                order.StockRestored = true;
                restock = true;
            }
            else if (order.Status != OrderStatus.Cancelled)
            {
                order.Status = OrderStatus.Cancelled;
            }
            else
            {
                return;
            }
        }
        else
        {
            order.Status = status;
        }

        order.UpdatedAt = now;

        if (restock)
        {
            foreach (var item in order.Items)
            {
                if (item.VariantId is null) continue;
                await _db.ProductVariants
                    .Where(v => v.Id == item.VariantId)
                    .ExecuteUpdateAsync(s => s.SetProperty(v => v.StockQuantity, v => v.StockQuantity + item.Quantity));
            }
        }

        order.History.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            Status = status,
            Note = note,
            UpdatedBy = updatedBy
        });

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private IQueryable<Order> GetOrderQuery() => _db.Orders
        .Include(o => o.Items)
        .Include(o => o.History)
        .Include(o => o.Transactions);
}
