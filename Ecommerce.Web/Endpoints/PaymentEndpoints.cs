using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Ecommerce.Web.Services;

namespace Ecommerce.Web.Endpoints;

public static class PaymentEndpoints
{
    public static void MapPaymentCallbacks(this WebApplication app)
    {
        var payments = app.MapGroup("/payments").DisableAntiforgery();

        payments.MapPost("/sslcommerz/ipn", HandleSslCommerz);
        payments.MapPost("/sslcommerz/success", HandleSslCommerz);
        payments.MapGet("/sslcommerz/success", HandleSslCommerz);
        payments.MapPost("/sslcommerz/fail", HandleSslCommerzFailure);
        payments.MapPost("/sslcommerz/cancel", HandleSslCommerzFailure);
        payments.MapGet("/bkash/callback", HandleBkashCallback);
        payments.MapPost("/bkash/callback", HandleBkashCallback);
    }

    private static async Task<IResult> HandleSslCommerz(HttpRequest request, CheckoutService orders, PaymentService paymentService)
    {
        IFormCollection? form = request.HasFormContentType ? await request.ReadFormAsync() : null;
        var tranId = CallbackValue(request, form, "tran_id");
        var valId = CallbackValue(request, form, "val_id");
        var status = CallbackValue(request, form, "status");

        var order = await orders.GetOrderAsync(tranId);
        if (order is null)
            return Results.Redirect("/");

        var validated = status is "VALID" or "VALIDATED"
            ? await paymentService.ValidateSslCommerzAsync(valId)
            : null;

        if (order.PaymentMethod == PaymentMethod.SslCommerz && validated is not null
            && validated.OrderNumber == order.OrderNumber
            && validated.Reference == valId
            && validated.Currency.Equals("BDT", StringComparison.OrdinalIgnoreCase)
            && validated.Amount == order.Total)
        {
            await paymentService.MarkPaidAsync(order, validated.Reference,
                form?.ToString() ?? request.QueryString.Value,
                "Payment confirmed by SSLCommerz.");
        }

        return Results.Redirect($"/order/{order.OrderNumber}");
    }

    private static async Task<IResult> HandleSslCommerzFailure(HttpRequest request, CheckoutService orders, PaymentService paymentService)
    {
        var form = await request.ReadFormAsync();
        var order = await orders.GetOrderAsync(form["tran_id"].ToString());
        if (order is null)
            return Results.Redirect("/");

        if (order.PaymentMethod != PaymentMethod.SslCommerz)
            return Results.Redirect($"/order/{order.OrderNumber}");

        await paymentService.MarkFailedAsync(order, "Payment was cancelled or failed at SSLCommerz.");
        return Results.Redirect($"/order/{order.OrderNumber}");
    }

    private static async Task<IResult> HandleBkashCallback(HttpRequest request, CheckoutService orders, PaymentService paymentService)
    {
        var paymentId = request.Query["paymentID"].ToString();
        var status = request.Query["status"].ToString();
        var orderId = int.TryParse(request.Query["orderId"], out var id) ? id : 0;

        var order = orderId > 0 ? await orders.GetOrderWithDetailsAsync(orderId) : null;
        if (order is null)
            return Results.Redirect("/");

        var validated = status.Equals("success", StringComparison.OrdinalIgnoreCase)
            ? await paymentService.ExecuteBkashPaymentAsync(paymentId)
            : null;

        if (order.PaymentMethod == PaymentMethod.Bkash && validated is not null
            && validated.OrderNumber == order.OrderNumber
            && validated.PaymentId == paymentId
            && validated.Currency.Equals("BDT", StringComparison.OrdinalIgnoreCase)
            && validated.Amount == order.Total)
        {
            await paymentService.MarkPaidAsync(order, validated.Reference, request.QueryString.Value,
                "Payment confirmed by bKash.");
        }

        return Results.Redirect($"/order/{order.OrderNumber}");
    }

    private static string CallbackValue(HttpRequest request, IFormCollection? form, string key)
    {
        var value = form?[key].ToString();
        return string.IsNullOrWhiteSpace(value) ? request.Query[key].ToString() : value;
    }
}