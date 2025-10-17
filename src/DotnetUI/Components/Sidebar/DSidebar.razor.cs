using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DSidebar : DComponent
{
    [Parameter] public DSidebarVariant Variant { get; set; } = DSidebarVariant.Sidebar;
    [Parameter] public DSidebarSide Side { get; set; } = DSidebarSide.Left;
    [Parameter] public bool Collapsible { get; set; } = false;
    [Parameter] public bool IsCollapsed { get; set; } = false;
    [Parameter] public EventCallback<bool> IsCollapsedChanged { get; set; }

    private string GetVariantClass() => Variant switch
    {
        DSidebarVariant.Sidebar => "flex-col border-r bg-background",
        DSidebarVariant.Floating => "flex-col rounded-lg border shadow-md bg-background",
        DSidebarVariant.Inset => "flex-col border-r bg-muted/40",
        _ => "flex-col border-r bg-background"
    };

    private string GetSideClass() => Side switch
    {
        DSidebarSide.Left => "",
        DSidebarSide.Right => "border-l border-r-0",
        _ => ""
    };

    private string GetElementClass() => TwMerge.Merge(
        "flex h-full",
        GetVariantClass(),
        GetSideClass(),
        IsCollapsed ? "w-16" : "w-64",
        "transition-all duration-300",
        Class
    );

    public async Task ToggleCollapse()
    {
        IsCollapsed = !IsCollapsed;
        await IsCollapsedChanged.InvokeAsync(IsCollapsed);
    }
}
