using System.Text.Json;
using Ecommerce.Common.Configuration;
using Ecommerce.DataAccess.Interfaces;
using Ecommerce.Domain.Dtos;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Microsoft.Extensions.Options;

namespace Ecommerce.Web.Services;

public class PaymentService
{
    private readonly IPaymentManager _payments;
    private readonly PaymentOptions _pay;
    private readonly IHttpClientFactory _http;
    private readonly ILogger<PaymentService> _log;

    public PaymentService(IPaymentManager payments, IOptions<PaymentOptions> pay,
        IHttpClientFactory http, ILogger<PaymentService> log)
    {
        _payments = payments;
        _pay = pay.Value;
        _http = http;
        _log = log;
    }

    public async Task<PaymentInitiation> InitiateAsync(Order order, string baseUrl)
    {
        if (order.PaymentStatus == PaymentStatus.Paid || order.PaymentMethod == PaymentMethod.Cod)
            return new PaymentInitiation("done");

        var gatewayMode = !string.Equals(_pay.Mode, "Simulated", StringComparison.OrdinalIgnoreCase);
        if (!gatewayMode)
            return new PaymentInitiation("simulate", $"/pay/{order.Id}");

        switch (order.PaymentMethod)
        {
            case PaymentMethod.SslCommerz when _pay.SslCommerz.IsConfigured:
                return new PaymentInitiation("redirect-form", $"{_pay.SslCommerz.ApiBase}/gwprocess/v4/api.php",
                    BuildSslCommerzForm(order, baseUrl));

            case PaymentMethod.Bkash when _pay.Bkash.IsConfigured:
                var bkashUrl = await CreateBkashPaymentAsync(order, baseUrl);
                return bkashUrl is null
                    ? new PaymentInitiation("unavailable", Message: "bKash checkout could not be started. Please try another method.")
                    : new PaymentInitiation("redirect", bkashUrl);

            case PaymentMethod.Nagad when _pay.Nagad.IsConfigured:
                return new PaymentInitiation("unavailable", Message: "Nagad is not activated yet for this store. Please choose another payment method.");

            default:
                return new PaymentInitiation("unavailable",
                    Message: "This payment method is not configured yet. Please choose another method.");
        }
    }

    private Dictionary<string, string> BuildSslCommerzForm(Order order, string baseUrl) => new()
    {
        ["store_id"] = _pay.SslCommerz.StoreId,
        ["store_passwd"] = _pay.SslCommerz.StorePassword,
        ["total_amount"] = order.Total.ToString("0.00"),
        ["currency"] = "BDT",
        ["tran_id"] = order.OrderNumber,
        ["success_url"] = $"{baseUrl}payments/sslcommerz/success",
        ["fail_url"] = $"{baseUrl}payments/sslcommerz/fail",
        ["cancel_url"] = $"{baseUrl}payments/sslcommerz/cancel",
        ["ipn_url"] = $"{baseUrl}payments/sslcommerz/ipn",
        ["cus_name"] = order.RecipientName,
        ["cus_email"] = order.Email,
        ["cus_phone"] = order.Phone,
        ["cus_add1"] = order.AddressLine,
        ["cus_city"] = order.City,
        ["cus_postcode"] = order.PostalCode ?? "1000",
        ["cus_country"] = "Bangladesh",
        ["ship_name"] = order.RecipientName,
        ["ship_add1"] = order.AddressLine,
        ["ship_city"] = order.City,
        ["ship_country"] = "Bangladesh",
        ["shipping_method"] = "NO",
        ["product_name"] = $"Order {order.OrderNumber}",
        ["product_category"] = "General",
        ["product_profile"] = "general",
        ["value_a"] = order.Id.ToString()
    };

    private async Task<string?> CreateBkashPaymentAsync(Order order, string baseUrl)
    {
        try
        {
            var client = _http.CreateClient();
            var o = _pay.Bkash;

            using var tokenRequest = new HttpRequestMessage(HttpMethod.Post, $"{o.ApiBase}/checkout/token/grant");
            tokenRequest.Headers.Add("username", o.Username);
            tokenRequest.Headers.Add("password", o.Password);
            tokenRequest.Content = JsonContent.Create(new { app_key = o.AppKey, app_secret = o.AppSecret });

            var tokenResponse = await client.SendAsync(tokenRequest);
            if (!tokenResponse.IsSuccessStatusCode)
            {
                _log.LogWarning("bKash token request failed with {Status}", tokenResponse.StatusCode);
                return null;
            }

            using var tokenJson = JsonDocument.Parse(await tokenResponse.Content.ReadAsStringAsync());
            if (!tokenJson.RootElement.TryGetProperty("id_token", out var tokenElement))
                return null;
            var token = tokenElement.GetString();

            using var createRequest = new HttpRequestMessage(HttpMethod.Post, $"{o.ApiBase}/checkout/payment/create");
            createRequest.Headers.Add("Authorization", token);
            createRequest.Headers.Add("X-APP-Key", o.AppKey);
            createRequest.Content = JsonContent.Create(new
            {
                amount = order.Total.ToString("0.00"),
                currency = "BDT",
                intent = "sale",
                merchantInvoiceNumber = order.OrderNumber,
                callbackURL = $"{baseUrl}payments/bkash/callback?orderId={order.Id}"
            });

            var createResponse = await client.SendAsync(createRequest);
            using var createJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
            return createJson.RootElement.TryGetProperty("bkashURL", out var url) ? url.GetString() : null;
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "bKash checkout create failed");
            return null;
        }
    }

    public async Task CompleteSimulatedAsync(Order order, string providerLabel)
    {
        if (!string.Equals(_pay.Mode, "Simulated", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Simulated payment is only available in Simulated mode.");

        await _payments.MarkPaidAsync(order, $"SIM-{Guid.NewGuid():N}"[..20], "Simulated gateway payment",
            $"Payment received via {providerLabel} (sandbox simulation).");
    }

    public Task MarkPaidAsync(Order order, string? providerReference, string? rawPayload, string note) =>
        _payments.MarkPaidAsync(order, providerReference, rawPayload, note);

    public Task MarkFailedAsync(Order order, string note) => _payments.MarkFailedAsync(order, note);

    public async Task<ValidatedPayment?> ValidateSslCommerzAsync(string valId)
    {
        var o = _pay.SslCommerz;
        if (!o.IsConfigured || string.IsNullOrWhiteSpace(valId))
            return null;

        try
        {
            var client = _http.CreateClient();
            var url = $"{o.ApiBase}/validator/api/validationserverAPI.php?val_id={Uri.EscapeDataString(valId)}&store_id={Uri.EscapeDataString(o.StoreId)}&store_passwd={Uri.EscapeDataString(o.StorePassword)}&format=json";
            using var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = json.RootElement;
            if (!TryGetString(root, "status", out var status) || status is not ("VALID" or "VALIDATED"))
                return null;
            if (!TryGetString(root, "val_id", out var reference) || !TryGetString(root, "tran_id", out var orderNumber)
                || !TryGetString(root, "currency", out var currency) || !TryGetDecimal(root, "amount", out var amount))
                return null;

            return new ValidatedPayment(reference, amount, currency, orderNumber);
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "SSLCommerz validation failed");
            return null;
        }
    }

    public async Task<ValidatedPayment?> ExecuteBkashPaymentAsync(string paymentId)
    {
        var o = _pay.Bkash;
        if (!o.IsConfigured || string.IsNullOrWhiteSpace(paymentId))
            return null;

        try
        {
            var client = _http.CreateClient();

            using var tokenRequest = new HttpRequestMessage(HttpMethod.Post, $"{o.ApiBase}/checkout/token/grant");
            tokenRequest.Headers.Add("username", o.Username);
            tokenRequest.Headers.Add("password", o.Password);
            tokenRequest.Content = JsonContent.Create(new { app_key = o.AppKey, app_secret = o.AppSecret });
            using var tokenResponse = await client.SendAsync(tokenRequest);
            if (!tokenResponse.IsSuccessStatusCode)
                return null;
            using var tokenJson = JsonDocument.Parse(await tokenResponse.Content.ReadAsStringAsync());
            if (!TryGetString(tokenJson.RootElement, "id_token", out var token))
                return null;

            using var executeRequest = new HttpRequestMessage(HttpMethod.Post, $"{o.ApiBase}/checkout/payment/execute/{Uri.EscapeDataString(paymentId)}");
            executeRequest.Headers.Add("Authorization", token);
            executeRequest.Headers.Add("X-APP-Key", o.AppKey);
            executeRequest.Content = JsonContent.Create(new { });

            using var executeResponse = await client.SendAsync(executeRequest);
            if (!executeResponse.IsSuccessStatusCode)
                return null;
            using var executeJson = JsonDocument.Parse(await executeResponse.Content.ReadAsStringAsync());
            var root = executeJson.RootElement;
            if (!TryGetString(root, "transactionStatus", out var status) || status != "Completed"
                || !TryGetString(root, "paymentID", out var providerPaymentId)
                || !TryGetString(root, "merchantInvoiceNumber", out var orderNumber)
                || !TryGetString(root, "currency", out var currency)
                || !TryGetDecimal(root, "amount", out var amount))
                return null;

            var reference = TryGetString(root, "trxID", out var transactionId) ? transactionId : providerPaymentId;
            return new ValidatedPayment(reference, amount, currency, orderNumber, providerPaymentId);
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "bKash execute failed");
            return null;
        }
    }

    private static bool TryGetString(JsonElement element, string name, out string value)
    {
        if (element.TryGetProperty(name, out var property) && property.ValueKind == JsonValueKind.String
            && property.GetString() is { } text && !string.IsNullOrWhiteSpace(text))
        {
            value = text;
            return true;
        }

        value = "";
        return false;
    }

    private static bool TryGetDecimal(JsonElement element, string name, out decimal value)
    {
        if (element.TryGetProperty(name, out var property))
        {
            if (property.ValueKind == JsonValueKind.Number && property.TryGetDecimal(out value))
                return true;
            if (property.ValueKind == JsonValueKind.String
                && decimal.TryParse(property.GetString(), System.Globalization.CultureInfo.InvariantCulture, out value))
                return true;
        }

        value = 0;
        return false;
    }
}
