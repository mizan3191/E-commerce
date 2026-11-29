namespace Ecommerce.Domain.Dtos;

public sealed record ValidatedPayment(string Reference, decimal Amount, string Currency, string OrderNumber, string? PaymentId = null);
