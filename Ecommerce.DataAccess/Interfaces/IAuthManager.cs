using Ecommerce.Domain.Entities;

namespace Ecommerce.DataAccess.Interfaces;

public interface IAuthManager
{
    Task<Customer?> ValidateCustomerAsync(string email, string password);
    Task<AdminUser?> ValidateAdminAsync(string email, string password);
    Task<(Customer? Customer, string? Error)> RegisterAsync(string fullName, string email, string phone, string password);
    Task<Customer?> GetCustomerAsync(int customerId);
}
