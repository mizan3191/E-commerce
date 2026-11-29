namespace Ecommerce.Domain.Dtos;

public sealed record PaymentInitiation(string Kind, string? Url = null, Dictionary<string, string>? Form = null, string? Message = null);
