using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public List<Product> Products { get; set; } = new();
    public List<CategoryAttribute> Attributes { get; set; } = new();
}

public class AttributeDefinition
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Key { get; set; } = "";
    public string? Description { get; set; }
    public AttributeInputType InputType { get; set; } = AttributeInputType.Select;
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public List<CategoryAttribute> Categories { get; set; } = new();
    public List<ProductAttributeValue> ProductValues { get; set; } = new();
    public List<ProductVariantOption> VariantOptions { get; set; } = new();
}

public class CategoryAttribute
{
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public int AttributeDefinitionId { get; set; }
    public AttributeDefinition? Definition { get; set; }
    public bool IsVariantOption { get; set; }
    public bool IsRequired { get; set; } = true;
    public int SortOrder { get; set; }
}

public class ProductAttributeValue
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int AttributeDefinitionId { get; set; }
    public AttributeDefinition? Definition { get; set; }
    public string Value { get; set; } = "";
}

public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public string? Brand { get; set; }
    public string? Fabric { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public bool IsNewArrival { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<ProductImage> Images { get; set; } = new();
    public List<ProductAttributeValue> AttributeValues { get; set; } = new();
    public List<ProductVariant> Variants { get; set; } = new();
}

public class ProductImage
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string Url { get; set; } = "";
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
}

public class ProductVariant
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string OptionKey { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
    public List<ProductVariantOption> Options { get; set; } = new();
}

public class ProductVariantOption
{
    public int VariantId { get; set; }
    public ProductVariant? Variant { get; set; }
    public int AttributeDefinitionId { get; set; }
    public AttributeDefinition? Definition { get; set; }
    public string Value { get; set; } = "";
    public string? ColorHex { get; set; }
}

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string? AddressLine { get; set; }
    public string? City { get; set; }
    public string? Area { get; set; }
    public string? PostalCode { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Order> Orders { get; set; } = new();
}

public class AdminUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public string RecipientName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string AddressLine { get; set; } = "";
    public string City { get; set; } = "";
    public string Area { get; set; } = "";
    public string? PostalCode { get; set; }
    public string? CustomerNote { get; set; }

    public decimal Subtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }

    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public bool StockRestored { get; set; }

    public string? DeliveryCourier { get; set; }
    public string? TrackingNumber { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = new();
    public List<OrderStatusHistory> History { get; set; } = new();
    public List<PaymentTransaction> Transactions { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public int? VariantId { get; set; }
    public string ProductName { get; set; } = "";
    public string ProductSlug { get; set; } = "";
    public string VariantOptionsJson { get; set; } = "[]";
    public string Sku { get; set; } = "";
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderStatusHistory
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public OrderStatus Status { get; set; }
    public string? Note { get; set; }
    public string UpdatedBy { get; set; } = "System";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class PaymentTransaction
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public PaymentMethod Provider { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Initiated;
    public decimal Amount { get; set; }
    public string? ProviderTransactionId { get; set; }
    public string? Reference { get; set; }
    public string? RawPayload { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}