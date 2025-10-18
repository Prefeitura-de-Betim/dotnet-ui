using Microsoft.JSInterop;

namespace DotnetUI.Playground.Services;

public class ThemeService
{
    private readonly IJSRuntime _jsRuntime;
    private string _theme = "dark";
    private IJSObjectReference? _module;
    public event Action? OnThemeChanged;

    public ThemeService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public string Theme
    {
        get => _theme;
        private set
        {
            if (_theme != value)
            {
                _theme = value;
                OnThemeChanged?.Invoke();
            }
        }
    }

    public async Task InitializeAsync()
    {
        try
        {
            _module = await _jsRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./js/theme.js");

            var savedTheme = await _module.InvokeAsync<string>("initTheme");
            Theme = savedTheme;
        }
        catch
        {
            // If JS interop fails, use default theme
            Theme = "dark";
        }
    }

    public async Task ToggleThemeAsync()
    {
        var newTheme = Theme == "dark" ? "light" : "dark";
        await SetThemeAsync(newTheme);
    }

    public async Task SetThemeAsync(string theme)
    {
        if (_module != null)
        {
            try
            {
                await _module.InvokeVoidAsync("setTheme", theme);
                Theme = theme;
            }
            catch
            {
                // Fallback if JS fails
                Theme = theme;
            }
        }
        else
        {
            Theme = theme;
        }
    }

    public bool IsDark => Theme == "dark";
}
