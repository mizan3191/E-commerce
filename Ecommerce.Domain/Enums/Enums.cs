namespace Ecommerce.Domain.Enums;

public enum AttributeInputType
{
    Text = 0,
    Select = 1,
    Color = 2,
    Number = 3,
    Boolean = 4
}

public enum OrderStatus
{
    Placed = 0,
    Confirmed = 1,
    Processing = 2,
    Packed = 3,
    Shipped = 4,
    OutForDelivery = 5,
    Delivered = 6,
    Cancelled = 7
}

public enum PaymentMethod
{
    Cod = 0,
    Bkash = 1,
    SslCommerz = 2,
    Nagad = 3
}

public enum PaymentStatus
{
    Pending = 0,
    Paid = 1,
    Failed = 2,
    Refunded = 3
}

public enum TransactionStatus
{
    Initiated = 0,
    Completed = 1,
    Failed = 2
}