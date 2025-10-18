namespace DotnetUI.Playground.Models;

public class MenuConfig
{
    public List<MenuSection> Sections { get; set; } = new();
}

public class MenuSection
{
    public string Id { get; set; } = string.Empty;
    public string TitleKey { get; set; } = string.Empty;
    public List<MenuItem>? Items { get; set; }
    public List<MenuCategory>? Categories { get; set; }
}

public class MenuCategory
{
    public string Id { get; set; } = string.Empty;
    public string TitleKey { get; set; } = string.Empty;
    public List<MenuItem> Items { get; set; } = new();
}

public class MenuItem
{
    public string TitleKey { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
