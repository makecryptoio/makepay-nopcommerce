using Microsoft.AspNetCore.Http;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Plugin.Payments.MakePay.Services;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Payments;
using Nop.Services.Plugins;

namespace Nop.Plugin.Payments.MakePay;

public sealed class MakePayPaymentProcessor : BasePlugin, IPaymentMethod
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILocalizationService _localizationService;
    private readonly ISettingService _settingService;
    private readonly IWebHelper _webHelper;
    private readonly MakePayCheckoutClient _checkoutClient;
    private readonly MakePayPaymentSettings _settings;

    public MakePayPaymentProcessor(
        IHttpContextAccessor httpContextAccessor,
        ILocalizationService localizationService,
        ISettingService settingService,
        IWebHelper webHelper,
        MakePayCheckoutClient checkoutClient,
        MakePayPaymentSettings settings)
    {
        _httpContextAccessor = httpContextAccessor;
        _localizationService = localizationService;
        _settingService = settingService;
        _webHelper = webHelper;
        _checkoutClient = checkoutClient;
        _settings = settings;
    }

    public bool SupportCapture => false;
    public bool SupportPartiallyRefund => false;
    public bool SupportRefund => false;
    public bool SupportVoid => false;
    public RecurringPaymentType RecurringPaymentType => RecurringPaymentType.NotSupported;
    public PaymentMethodType PaymentMethodType => PaymentMethodType.Redirection;
    public bool SkipPaymentInfo => true;

    public Task<ProcessPaymentResult> ProcessPaymentAsync(ProcessPaymentRequest processPaymentRequest)
    {
        return Task.FromResult(new ProcessPaymentResult
        {
            NewPaymentStatus = PaymentStatus.Pending
        });
    }

    public async Task<string> GetPaymentMethodDescriptionAsync()
    {
        return await _localizationService.GetResourceAsync("Plugins.Payments.MakePay.PaymentMethodDescription");
    }

    public async Task PostProcessPaymentAsync(PostProcessPaymentRequest postProcessPaymentRequest)
    {
        var order = postProcessPaymentRequest.Order;
        var checkout = await _checkoutClient.CreateCheckoutAsync(order);
        _httpContextAccessor.HttpContext?.Response.Redirect(checkout.CheckoutUrl);
    }

    public Task<bool> HidePaymentMethodAsync(IList<ShoppingCartItem> cart)
    {
        return Task.FromResult(!_settings.Enabled);
    }

    public Task<decimal> GetAdditionalHandlingFeeAsync(IList<ShoppingCartItem> cart)
    {
        return Task.FromResult(_settings.AdditionalFee);
    }

    public Task<CapturePaymentResult> CaptureAsync(CapturePaymentRequest capturePaymentRequest)
    {
        return Task.FromResult(new CapturePaymentResult { Errors = new[] { "Capture is not supported by MakePay checkout." } });
    }

    public Task<RefundPaymentResult> RefundAsync(RefundPaymentRequest refundPaymentRequest)
    {
        return Task.FromResult(new RefundPaymentResult { Errors = new[] { "Refunds should be handled from the MakePay dashboard or backend workflow." } });
    }

    public Task<VoidPaymentResult> VoidAsync(VoidPaymentRequest voidPaymentRequest)
    {
        return Task.FromResult(new VoidPaymentResult { Errors = new[] { "Void is not supported by MakePay checkout." } });
    }

    public Task<ProcessPaymentResult> ProcessRecurringPaymentAsync(ProcessPaymentRequest processPaymentRequest)
    {
        return Task.FromResult(new ProcessPaymentResult { Errors = new[] { "Recurring payments are not supported by this MakePay plugin." } });
    }

    public Task<CancelRecurringPaymentResult> CancelRecurringPaymentAsync(CancelRecurringPaymentRequest cancelPaymentRequest)
    {
        return Task.FromResult(new CancelRecurringPaymentResult());
    }

    public Task<bool> CanRePostProcessPaymentAsync(Order order)
    {
        return Task.FromResult(order.PaymentStatus == PaymentStatus.Pending);
    }

    public Task<IList<string>> ValidatePaymentFormAsync(IFormCollection form)
    {
        return Task.FromResult<IList<string>>(new List<string>());
    }

    public Task<ProcessPaymentRequest> GetPaymentInfoAsync(IFormCollection form)
    {
        return Task.FromResult(new ProcessPaymentRequest());
    }

    public override string GetConfigurationPageUrl()
    {
        return $"{_webHelper.GetStoreLocation()}Admin/PaymentMakePay/Configure";
    }

    public string GetPublicViewComponentName()
    {
        return "PaymentMakePay";
    }

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new MakePayPaymentSettings
        {
            Enabled = false,
            ApiBaseUrl = "https://api.makepay.io",
            CheckoutDescription = "Order {0}"
        });

        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.Payments.MakePay.Fields.Enabled"] = "Enabled",
            ["Plugins.Payments.MakePay.Fields.ApiBaseUrl"] = "API base URL",
            ["Plugins.Payments.MakePay.Fields.ApiToken"] = "API token",
            ["Plugins.Payments.MakePay.Fields.WebhookSigningSecret"] = "Webhook signing secret",
            ["Plugins.Payments.MakePay.Fields.CheckoutDescription"] = "Checkout description",
            ["Plugins.Payments.MakePay.PaymentMethodDescription"] = "Pay securely with MakePay checkout."
        });

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<MakePayPaymentSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Payments.MakePay");
        await base.UninstallAsync();
    }
}
