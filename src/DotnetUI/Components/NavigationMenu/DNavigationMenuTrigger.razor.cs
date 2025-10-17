using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DNavigationMenuTriggerBase : ComponentBase
{
    [CascadingParameter] public DNavigationMenuItemBase? NavigationMenuItem { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "group inline-flex h-10 w-max items-center justify-center rounded-md bg-background px-4 py-2 text-sm font-medium",
        "transition-colors hover:bg-accent hover:text-accent-foreground",
        "focus:bg-accent focus:text-accent-foreground focus:outline-none",
        "disabled:pointer-events-none disabled:opacity-50",
        "data-[active]:bg-accent/50 data-[state=open]:bg-accent/50",
        Class
    );

    protected async Task HandleClick()
    {
        if (NavigationMenuItem != null)
        {
            await NavigationMenuItem.ToggleOpen();
        }
    }
}
