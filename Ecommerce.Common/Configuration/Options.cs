namespace Ecommerce.Common.Configuration;

public class StoreOptions
{
    public string Name { get; set; } = "Novera";
    public string Tagline { get; set; } = "";
    public string SupportPhone { get; set; } = "";
    public string SupportEmail { get; set; } = "";
    public string CurrencySymbol { get; set; } = "৳";
    public decimal InsideDhakaFee { get; set; } = 60;
    public decimal OutsideDhakaFee { get; set; } = 120;
    public decimal FreeShippingThreshold { get; set; } = 3000;
}

public class PaymentOptions
{
    public string Mode { get; set; } = "Sandbox";
    public SslCommerzOptions SslCommerz { get; set; } = new();
    public BkashOptions Bkash { get; set; } = new();
    public NagadOptions Nagad { get; set; } = new();
}

public class SslCommerzOptions
{
    public string StoreId { get; set; } = "";
    public string StorePassword { get; set; } = "";
    public string SandboxApi { get; set; } = "https://sandbox.sslcommerz.com";
    public string LiveApi { get; set; } = "https://securepay.sslcommerz.com";
    public bool UseLive { get; set; }
    public bool IsConfigured => !string.IsNullOrWhiteSpace(StoreId) && !string.IsNullOrWhiteSpace(StorePassword);
    public string ApiBase => UseLive ? LiveApi : SandboxApi;
}

public class BkashOptions
{
    public string AppKey { get; set; } = "";
    public string AppSecret { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string SandboxApi { get; set; } = "https://tokenized.sandbox.bka.sh/v1.2.0-beta";
    public string LiveApi { get; set; } = "https://tokenized.pay.bka.sh/v1.2.0-beta";
    public bool UseLive { get; set; }
    public bool IsConfigured => !string.IsNullOrWhiteSpace(AppKey) && !string.IsNullOrWhiteSpace(AppSecret)
        && !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);
    public string ApiBase => UseLive ? LiveApi : SandboxApi;
}

public class NagadOptions
{
    public string MerchantId { get; set; } = "";
    public string MerchantPrivateKey { get; set; } = "";
    public string MerchantPublicKey { get; set; } = "";
    public string PgPublicKey { get; set; } = "";
    public string SandboxApi { get; set; } = "https://sandbox.nagad.com.bd/api/dfs";
    public string LiveApi { get; set; } = "https://api.mynagad.com/api/dfs";
    public bool UseLive { get; set; }
    public bool IsConfigured => !string.IsNullOrWhiteSpace(MerchantId)
        && !string.IsNullOrWhiteSpace(MerchantPrivateKey) && !string.IsNullOrWhiteSpace(PgPublicKey);
    public string ApiBase => UseLive ? LiveApi : SandboxApi;
}