using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain;

public static class OrderStatusFlow
{
    public static readonly OrderStatus[] Steps =
    [
        OrderStatus.Placed,
        OrderStatus.Confirmed,
        OrderStatus.Processing,
        OrderStatus.Packed,
        OrderStatus.Shipped,
        OrderStatus.OutForDelivery,
        OrderStatus.Delivered
    ];

    public static bool IsTerminal(OrderStatus status) =>
        status is OrderStatus.Delivered or OrderStatus.Cancelled;

    public static int StepIndex(OrderStatus status) => Array.IndexOf(Steps, status);
}
