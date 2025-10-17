using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DTabsTriggerBase : ComponentBase
{
    [CascadingParameter] public DTabsBase? Tabs { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Value { get; set; }
    [Parameter] public string? Class { get; set; }

    protected bool IsActive => Tabs?.IsTabActive(Value ?? string.Empty) ?? false;

    protected string ComputedClass => VariantUtility.Cn(
        "inline-flex items-center justify-center whitespace-nowrap rounded-sm px-3 py-1.5 text-sm font-medium ring-offset-background transition-all",
        "focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2",
        "disabled:pointer-events-none disabled:opacity-50",
        IsActive ? "bg-background text-foreground shadow-sm" : "",
        Class
    );

    protected async Task HandleClick()
    {
        if (Tabs != null && Value != null)
        {
            await Tabs.SetValue(Value);
        }
    }
}
