using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Payments;
using Nop.Services.Configuration;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Plugin.Payments.MakePay.Models;

namespace Nop.Plugin.Payments.MakePay.Controllers;

[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public sealed class PaymentMakePayController : BasePaymentController
{
    private readonly INotificationService _notificationService;
    private readonly IOrderProcessingService _orderProcessingService;
    private readonly IOrderService _orderService;
    private readonly ISettingService _settingService;
    private readonly MakePayPaymentSettings _settings;

    public PaymentMakePayController(
        INotificationService notificationService,
        IOrderProcessingService orderProcessingService,
        IOrderService orderService,
        ISettingService settingService,
        MakePayPaymentSettings settings)
    {
        _notificationService = notificationService;
        _orderProcessingService = orderProcessingService;
        _orderService = orderService;
        _settingService = settingService;
        _settings = settings;
    }

    [AuthorizeAdmin]
    public IActionResult Configure()
    {
        var model = new ConfigurationModel
        {
            Enabled = _settings.Enabled,
            ApiBaseUrl = _settings.ApiBaseUrl,
            ApiToken = _settings.ApiToken,
            WebhookSigningSecret = _settings.WebhookSigningSecret,
            CheckoutDescription = _settings.CheckoutDescription,
            AdditionalFee = _settings.AdditionalFee,
            AdditionalFeePercentage = _settings.AdditionalFeePercentage
        };

        return View("~/Plugins/Payments.MakePay/Views/Admin/Configure.cshtml", model);
    }

    [HttpPost]
    [AuthorizeAdmin]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        if (!ModelState.IsValid)
            return Configure();

        _settings.Enabled = model.Enabled;
        _settings.ApiBaseUrl = model.ApiBaseUrl;
        _settings.ApiToken = model.ApiToken;
        _settings.WebhookSigningSecret = model.WebhookSigningSecret;
        _settings.CheckoutDescription = model.CheckoutDescription;
        _settings.AdditionalFee = model.AdditionalFee;
        _settings.AdditionalFeePercentage = model.AdditionalFeePercentage;

        await _settingService.SaveSettingAsync(_settings);
        _notificationService.SuccessNotification("MakePay settings saved.");

        return Configure();
    }

    [Area("")]
    [IgnoreAntiforgeryToken]
    [HttpPost("Plugins/PaymentMakePay/Webhook")]
    public async Task<IActionResult> Webhook()
    {
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var body = await reader.ReadToEndAsync();
        if (!IsValidSignature(body, Request.Headers[MakePayDefaults.WebhookSignatureHeader].ToString()))
            return Unauthorized();

        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;
        var status = root.TryGetProperty("status", out var statusElement) ? statusElement.GetString() : string.Empty;
        if (!string.Equals(status, "paid", StringComparison.OrdinalIgnoreCase))
            return Ok();

        var orderGuid = FindOrderGuid(root);
        if (orderGuid == Guid.Empty)
            return BadRequest("Missing nop order GUID.");

        var order = await _orderService.GetOrderByGuidAsync(orderGuid);
        if (order == null)
            return NotFound();

        if (order.PaymentStatus != PaymentStatus.Paid && _orderProcessingService.CanMarkOrderAsPaid(order))
            await _orderProcessingService.MarkOrderAsPaidAsync(order);

        return Ok();
    }

    private bool IsValidSignature(string body, string signature)
    {
        if (string.IsNullOrWhiteSpace(_settings.WebhookSigningSecret))
            return false;

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_settings.WebhookSigningSecret));
        var digest = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(body))).ToLowerInvariant();
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(digest),
            Encoding.UTF8.GetBytes(signature ?? string.Empty));
    }

    private static Guid FindOrderGuid(JsonElement root)
    {
        if (root.TryGetProperty("metadata", out var metadata) &&
            metadata.TryGetProperty(MakePayDefaults.CheckoutMetadataOrderGuid, out var guidElement) &&
            Guid.TryParse(guidElement.GetString(), out var orderGuid))
            return orderGuid;

        if (root.TryGetProperty("externalId", out var externalId) &&
            Guid.TryParse(externalId.GetString(), out var externalGuid))
            return externalGuid;

        return Guid.Empty;
    }
}
