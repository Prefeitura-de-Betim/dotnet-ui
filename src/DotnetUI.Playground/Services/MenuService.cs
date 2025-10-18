using DotnetUI.Playground.Configuration;
using DotnetUI.Playground.Models;

namespace DotnetUI.Playground.Services;

public class MenuService
{
    private MenuConfig? _cachedConfig;

    public MenuConfig GetMenuConfiguration()
    {
        _cachedConfig ??= MenuConfiguration.GetMenuConfig();
        return _cachedConfig;
    }
}
