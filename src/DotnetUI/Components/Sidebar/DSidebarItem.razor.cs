using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DSidebarItem : DComponentBase
{
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public RenderFragment? IconContent { get; set; }
    [Parameter] public RenderFragment? BadgeContent { get; set; }
    [Parameter] public bool IsActive { get; set; }
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    private string GetElementClass() => TwMerge.Merge(
        "flex w-full items-center rounded-md px-3 py-2 text-sm font-medium transition-colors hover:bg-accent hover:text-accent-foreground focus-visible:outline-none focus-visible:ring-1 focus-visible:ring-ring disabled:pointer-events-none disabled:opacity-50",
        IsActive ? "bg-accent text-accent-foreground" : "",
        Class
    );
}
