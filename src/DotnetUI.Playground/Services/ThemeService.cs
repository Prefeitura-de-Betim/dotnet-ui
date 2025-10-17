namespace DotnetUI.Playground.Services;

public class ThemeService
{
    private string _theme = "dark";
    public event Action? OnThemeChanged;

    public string Theme
    {
        get => _theme;
        set
        {
            if (_theme != value)
            {
                _theme = value;
                OnThemeChanged?.Invoke();
            }
        }
    }

    public void ToggleTheme()
    {
        Theme = Theme == "dark" ? "light" : "dark";
    }

    public bool IsDark => Theme == "dark";
}
