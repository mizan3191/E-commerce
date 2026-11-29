using Ecommerce.DataAccess.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.DataAccess.Managers;

public class PaymentManager : IPaymentManager
{
    private readonly AppDbContext _db;

    public PaymentManager(AppDbContext db) => _db = db;

    public async Task MarkPaidAsync(Order order, string? providerReference, string? rawPayload, string note)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;

        var claimed = await _db.Orders
            .Where(o => o.Id == order.Id
                && (o.PaymentStatus == PaymentStatus.Pending || o.PaymentStatus == PaymentStatus.Failed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(o => o.PaymentStatus, PaymentStatus.Paid)
                .SetProperty(o => o.UpdatedAt, now));

        if (claimed == 0)
            return;

        order.PaymentStatus = PaymentStatus.Paid;
        order.UpdatedAt = now;
        if (order.Status == OrderStatus.Placed)
        {
            var confirmed = await _db.Orders
                .Where(o => o.Id == order.Id && o.Status == OrderStatus.Placed)
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, OrderStatus.Confirmed));
            if (confirmed == 1)
                order.Status = OrderStatus.Confirmed;
        }

        var paymentTransaction = order.Transactions.OrderByDescending(t => t.Id).FirstOrDefault();
        if (paymentTransaction is null)
        {
            paymentTransaction = new PaymentTransaction { OrderId = order.Id, Provider = order.PaymentMethod, Amount = order.Total };
            order.Transactions.Add(paymentTransaction);
        }
        paymentTransaction.Status = TransactionStatus.Completed;
        paymentTransaction.ProviderTransactionId = providerReference;
        paymentTransaction.RawPayload = rawPayload;
        paymentTransaction.CompletedAt = now;

        order.History.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            Status = order.Status,
            Note = note,
            UpdatedBy = "Payment gateway"
        });

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task MarkFailedAsync(Order order, string note)
    {
        if (order.PaymentStatus is PaymentStatus.Paid or PaymentStatus.Refunded)
            return;

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var changed = await _db.Orders
            .Where(o => o.Id == order.Id && o.PaymentStatus == PaymentStatus.Pending)
            .ExecuteUpdateAsync(s => s
                .SetProperty(o => o.PaymentStatus, PaymentStatus.Failed)
                .SetProperty(o => o.UpdatedAt, now));

        if (changed == 0)
            return;

        order.PaymentStatus = PaymentStatus.Failed;
        order.UpdatedAt = now;

        var paymentTransaction = order.Transactions.OrderByDescending(t => t.Id).FirstOrDefault();
        if (paymentTransaction is not null)
            paymentTransaction.Status = TransactionStatus.Failed;

        order.History.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            Status = order.Status,
            Note = note,
            UpdatedBy = "Payment gateway"
        });

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
