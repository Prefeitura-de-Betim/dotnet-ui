using DotnetUI.Playground.Components;
using DotnetUI.Playground.Services;
using DotnetUI.Services;
using System.Globalization;
using TailwindMerge;

var builder = WebApplication.CreateBuilder(args);

// Configure localization
builder.Services.AddLocalization(options => options.ResourcesPath = "Localization");

builder.Services
    .AddSingleton<TwMerge>()
    .AddScoped<ThemeService>()
    .AddScoped<ToastService>()
    .AddSingleton<MenuService>()
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure supported cultures
var supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("pt-BR"),
    new CultureInfo("es")
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.FallBackToParentCultures = true;
    options.FallBackToParentUICultures = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

// Use request localization middleware
app.UseRequestLocalization();

app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
