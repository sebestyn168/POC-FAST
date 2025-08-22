using FAST.POC.Services.Interfaces;
using FAST.POC.Services.MAUI;

namespace Microsoft.Extensions.DependencyInjection;

public static class MauiConfiguration
{
    public static IServiceCollection ConfigureMauiServices(this IServiceCollection services)
    {
        services
            .AddSingleton<IPlatformService, MauiPlatformService>()
            ;

        return services;
    }
}
