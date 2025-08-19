using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services
    .AddFluentUIComponents()
    .AddScoped<ITooltipService, TooltipService>()
    .AddScoped<IDialogService, DialogService>()
    .AddScoped<IToastService, ToastService>()
    ;

builder.Services
    .ConfigureWebServices()
    ;

ModelViewMapperConfiguration.ConfigureModelViewMapper(FAST.POC.SliceTest.AssemblyMarker.Assembly);

await builder.Build().RunAsync();
