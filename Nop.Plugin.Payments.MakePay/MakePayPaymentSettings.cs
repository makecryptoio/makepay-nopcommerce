using Nop.Core.Configuration;

namespace Nop.Plugin.Payments.MakePay;

public sealed class MakePayPaymentSettings : ISettings
{
    public bool Enabled { get; set; }
    public string ApiBaseUrl { get; set; } = "https://api.makepay.io";
    public string ApiToken { get; set; } = string.Empty;
    public string WebhookSigningSecret { get; set; } = string.Empty;
    public string CheckoutDescription { get; set; } = "Order {0}";
    public decimal AdditionalFee { get; set; }
    public bool AdditionalFeePercentage { get; set; }
}
