using FAST.POC.Auto.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
   .AddAdditionalAssemblies(FAST.POC.Views.AssemblyMarker.Assembly)
   .AddInteractiveServerRenderMode()
   .AddInteractiveWebAssemblyRenderMode()
   .AddAdditionalAssemblies(typeof(FAST.POC.Auto.Client._Imports).Assembly);

app.Run();
