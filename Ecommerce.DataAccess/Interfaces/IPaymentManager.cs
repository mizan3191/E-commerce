using Ecommerce.Domain.Entities;

namespace Ecommerce.DataAccess.Interfaces;

public interface IPaymentManager
{
    Task MarkPaidAsync(Order order, string? providerReference, string? rawPayload, string note);
    Task MarkFailedAsync(Order order, string note);
}
