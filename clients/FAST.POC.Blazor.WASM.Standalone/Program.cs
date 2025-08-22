using FAST.POC.Blazor.WASM.Standalone;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
 
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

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
