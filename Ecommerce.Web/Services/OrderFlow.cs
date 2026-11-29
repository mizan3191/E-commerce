using Ecommerce.Domain;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Web.Services;

public static class OrderFlow
{
    public static readonly OrderStatus[] Steps = OrderStatusFlow.Steps;

    public static string Label(OrderStatus status) => status switch
    {
        OrderStatus.Placed => "Order placed",
        OrderStatus.Confirmed => "Confirmed",
        OrderStatus.Processing => "Processing",
        OrderStatus.Packed => "Packed",
        OrderStatus.Shipped => "Shipped",
        OrderStatus.OutForDelivery => "Out for delivery",
        OrderStatus.Delivered => "Delivered",
        _ => "Cancelled"
    };

    public static string Description(OrderStatus status) => status switch
    {
        OrderStatus.Placed => "We received your order",
        OrderStatus.Confirmed => "Order confirmed by the store",
        OrderStatus.Processing => "Items are being prepared",
        OrderStatus.Packed => "Packed and ready to ship",
        OrderStatus.Shipped => "Handed over to the courier",
        OrderStatus.OutForDelivery => "Courier is delivering today",
        OrderStatus.Delivered => "Delivered to you",
        _ => "Order cancelled"
    };

    public static string ChipClass(OrderStatus status) => status switch
    {
        OrderStatus.Placed => "st-placed",
        OrderStatus.Confirmed => "st-confirmed",
        OrderStatus.Processing => "st-processing",
        OrderStatus.Packed => "st-packed",
        OrderStatus.Shipped => "st-shipped",
        OrderStatus.OutForDelivery => "st-out",
        OrderStatus.Delivered => "st-delivered",
        _ => "st-cancelled"
    };

    public static bool IsTerminal(OrderStatus status) => OrderStatusFlow.IsTerminal(status);

    public static int StepIndex(OrderStatus status) => OrderStatusFlow.StepIndex(status);

    public static string PaymentLabel(PaymentMethod method) => method switch
    {
        PaymentMethod.Cod => "Cash on delivery",
        PaymentMethod.Bkash => "bKash",
        PaymentMethod.SslCommerz => "SSLCommerz",
        _ => "Nagad"
    };

    public static string PaymentChip(PaymentStatus status) => status switch
    {
        PaymentStatus.Paid => "pay-paid",
        PaymentStatus.Failed => "pay-failed",
        PaymentStatus.Refunded => "pay-refunded",
        _ => "pay-pending"
    };

    public static string PaymentLabel(PaymentStatus status) => status switch
    {
        PaymentStatus.Paid => "Paid",
        PaymentStatus.Failed => "Failed",
        PaymentStatus.Refunded => "Refunded",
        _ => "Payment pending"
    };
}