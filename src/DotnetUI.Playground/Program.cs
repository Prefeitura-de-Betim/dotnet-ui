using DotnetUI.Playground.Components;
using DotnetUI.Playground.Services;
using DotnetUI.Services;
using TailwindMerge;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddSingleton<TwMerge>()
    .AddScoped<ThemeService>()
    .AddScoped<ToastService>()
    .AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
