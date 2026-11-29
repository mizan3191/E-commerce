using Ecommerce.Common.Security;
using Ecommerce.DataAccess.Interfaces;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.DataAccess.Managers;

public class AuthManager : IAuthManager
{
    private readonly AppDbContext _db;

    public AuthManager(AppDbContext db) => _db = db;

    public async Task<Customer?> ValidateCustomerAsync(string email, string password)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Email == normalized && c.IsActive);
        if (customer is null || !PasswordHasher.Verify(password, customer.PasswordHash))
            return null;
        return customer;
    }

    public async Task<AdminUser?> ValidateAdminAsync(string email, string password)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var admin = await _db.AdminUsers.FirstOrDefaultAsync(a => a.Email == normalized && a.IsActive);
        if (admin is null || !PasswordHasher.Verify(password, admin.PasswordHash))
            return null;
        return admin;
    }

    public async Task<(Customer? Customer, string? Error)> RegisterAsync(string fullName, string email, string phone, string password)
    {
        var normalized = email.Trim().ToLowerInvariant();
        if (await _db.Customers.AnyAsync(c => c.Email == normalized))
            return (null, "An account with this email already exists.");

        var customer = new Customer
        {
            FullName = fullName.Trim(),
            Email = normalized,
            Phone = phone.Trim(),
            PasswordHash = PasswordHasher.Hash(password)
        };
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return (customer, null);
    }

    public Task<Customer?> GetCustomerAsync(int customerId) =>
        _db.Customers.FirstOrDefaultAsync(c => c.Id == customerId);
}
