using System.Security.Claims;
using Ecommerce.DataAccess.Interfaces;
using Ecommerce.Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Ecommerce.Web.Services;

public class AuthService
{
    private readonly IAuthManager _manager;

    public AuthService(IAuthManager manager) => _manager = manager;

    public Task<Customer?> ValidateCustomerAsync(string email, string password) =>
        _manager.ValidateCustomerAsync(email, password);

    public Task<AdminUser?> ValidateAdminAsync(string email, string password) =>
        _manager.ValidateAdminAsync(email, password);

    public Task<(Customer? Customer, string? Error)> RegisterAsync(string fullName, string email, string phone, string password) =>
        _manager.RegisterAsync(fullName, email, phone, password);

    public async Task<Customer?> GetCustomerAsync(ClaimsPrincipal user)
    {
        var id = GetId(user);
        return id is null ? null : await _manager.GetCustomerAsync(id.Value);
    }

    public static int? GetId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }

    public static ClaimsPrincipal BuildCustomerPrincipal(Customer customer) => Build(
        customer.Id, customer.FullName, customer.Email, "Customer");

    public static ClaimsPrincipal BuildAdminPrincipal(AdminUser admin) => Build(
        admin.Id, admin.FullName, admin.Email, "Admin");

    private static ClaimsPrincipal Build(int id, string name, string email, string role)
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role)
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        return new ClaimsPrincipal(identity);
    }

    public static AuthenticationProperties RememberMe() => new()
    {
        IsPersistent = true,
        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14)
    };
}
