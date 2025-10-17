using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DTabsContentBase : ComponentBase
{
    [CascadingParameter] public DTabsBase? Tabs { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Value { get; set; }
    [Parameter] public string? Class { get; set; }

    protected bool IsActive => Tabs?.IsTabActive(Value ?? string.Empty) ?? false;

    protected string ComputedClass => VariantUtility.Cn(
        "mt-2 ring-offset-background focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2",
        Class
    );
}
