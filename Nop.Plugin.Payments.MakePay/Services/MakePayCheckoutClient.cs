using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Nop.Core.Domain.Orders;

namespace Nop.Plugin.Payments.MakePay.Services;

public sealed class MakePayCheckoutClient
{
    private readonly HttpClient _httpClient;
    private readonly MakePayPaymentSettings _settings;

    public MakePayCheckoutClient(
        HttpClient httpClient,
        MakePayPaymentSettings settings)
    {
        _httpClient = httpClient;
        _settings = settings;
    }

    public async Task<MakePayCheckoutResponse> CreateCheckoutAsync(Order order)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiToken))
            throw new InvalidOperationException("MakePay API token is not configured.");

        var orderTotal = order.OrderTotal;
        var amountMinor = Decimal.ToInt64(decimal.Round(orderTotal * 100m, 0));
        var payload = new
        {
            amountMinor,
            currency = order.CustomerCurrencyCode,
            externalId = order.OrderGuid.ToString(),
            description = string.Format(_settings.CheckoutDescription, order.CustomOrderNumber),
            metadata = new Dictionary<string, string>
            {
                [MakePayDefaults.CheckoutMetadataOrderGuid] = order.OrderGuid.ToString(),
                ["nop_order_id"] = order.Id.ToString(),
                ["nop_custom_order_number"] = order.CustomOrderNumber
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, BuildUri("/v1/checkout/sessions"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiToken);
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var response = await _httpClient.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        response.EnsureSuccessStatusCode();

        return JsonSerializer.Deserialize<MakePayCheckoutResponse>(body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidOperationException("MakePay checkout response was empty.");
    }

    private Uri BuildUri(string path)
    {
        var baseUrl = _settings.ApiBaseUrl.TrimEnd('/');
        return new Uri(baseUrl + path);
    }
}

public sealed class MakePayCheckoutResponse
{
    public string CheckoutUrl { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public string PaymentId { get; set; } = string.Empty;
}
