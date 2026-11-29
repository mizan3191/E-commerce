using Ecommerce.DataAccess.Interfaces;
using Ecommerce.DataAccess.Managers;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.DataAccess.DependencyInjection;

public static class DataDependencyInjection
{
    public static IServiceCollection AddDataAccessManagers(this IServiceCollection services)
    {
        services.AddScoped<IAuthManager, AuthManager>();
        services.AddScoped<ICheckoutManager, CheckoutManager>();
        services.AddScoped<IOrderManager, OrderManager>();
        services.AddScoped<IPaymentManager, PaymentManager>();
        return services;
    }
}
