using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DTabsListBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "inline-flex h-10 items-center justify-center rounded-md bg-muted p-1 text-muted-foreground",
        Class
    );
}
