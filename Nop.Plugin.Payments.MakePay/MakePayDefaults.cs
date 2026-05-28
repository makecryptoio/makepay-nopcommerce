namespace Nop.Plugin.Payments.MakePay;

public static class MakePayDefaults
{
    public const string SystemName = "Payments.MakePay";
    public const string ConfigurationRouteName = "Plugin.Payments.MakePay.Configure";
    public const string WebhookRouteName = "Plugin.Payments.MakePay.Webhook";
    public const string CheckoutMetadataOrderGuid = "nop_order_guid";
    public const string WebhookSignatureHeader = "X-MakePay-Signature";
}
