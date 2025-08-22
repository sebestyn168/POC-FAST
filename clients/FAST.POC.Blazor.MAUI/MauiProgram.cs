using Microsoft.Extensions.Logging;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;
using Microsoft.Extensions.DependencyInjection;

namespace FAST.POC.Client.MAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

        builder.Services
            .AddFluentUIComponents()
            .AddScoped<ITooltipService, TooltipService>()
            .AddScoped<IDialogService, DialogService>()
            .AddScoped<IToastService, ToastService>()
            ;

        builder.Services
            .ConfigureMauiServices()
            ;

        ModelViewMapperConfiguration.ConfigureModelViewMapper(FAST.POC.SliceTest.AssemblyMarker.Assembly);

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
