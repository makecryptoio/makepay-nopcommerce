using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Payments.MakePay.Infrastructure;

public sealed class RouteProvider : IRouteProvider
{
    public int Priority => 0;

    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(
            name: MakePayDefaults.WebhookRouteName,
            pattern: "Plugins/PaymentMakePay/Webhook",
            defaults: new { controller = "PaymentMakePay", action = "Webhook" });
    }
}
