using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Core.Infrastructure.DependencyManagement;
using Nop.Plugin.Payments.MakePay.Services;

namespace Nop.Plugin.Payments.MakePay.Infrastructure;

public sealed class DependencyRegistrar : IDependencyRegistrar
{
    public int Order => 1;

    public void Register(IServiceCollection services, ITypeFinder typeFinder, NopConfig config)
    {
        services.AddHttpClient<MakePayCheckoutClient>();
    }
}
