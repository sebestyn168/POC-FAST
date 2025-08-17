using FAST.POC.Services.Interfaces;
using FAST.POC.Services.Web;

namespace Microsoft.Extensions.DependencyInjection;

public static class WebConfiguration
{
    public static IServiceCollection ConfigureWebServices(this IServiceCollection services)
    {
        services
            .AddSingleton<IPlatformService, WebPlatformService>()
            ;

        return services;
    }
}
