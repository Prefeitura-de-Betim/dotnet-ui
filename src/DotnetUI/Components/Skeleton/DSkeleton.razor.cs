using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DSkeletonBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "animate-pulse rounded-md bg-muted",
        Class
    );
}
