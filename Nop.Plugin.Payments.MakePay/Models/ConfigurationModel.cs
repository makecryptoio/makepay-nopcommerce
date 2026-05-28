using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Payments.MakePay.Models;

public sealed record ConfigurationModel : BaseNopModel
{
    [NopResourceDisplayName("Plugins.Payments.MakePay.Fields.Enabled")]
    public bool Enabled { get; set; }

    [NopResourceDisplayName("Plugins.Payments.MakePay.Fields.ApiBaseUrl")]
    public string ApiBaseUrl { get; set; } = string.Empty;

    [NopResourceDisplayName("Plugins.Payments.MakePay.Fields.ApiToken")]
    public string ApiToken { get; set; } = string.Empty;

    [NopResourceDisplayName("Plugins.Payments.MakePay.Fields.WebhookSigningSecret")]
    public string WebhookSigningSecret { get; set; } = string.Empty;

    [NopResourceDisplayName("Plugins.Payments.MakePay.Fields.CheckoutDescription")]
    public string CheckoutDescription { get; set; } = string.Empty;

    public decimal AdditionalFee { get; set; }
    public bool AdditionalFeePercentage { get; set; }
}
