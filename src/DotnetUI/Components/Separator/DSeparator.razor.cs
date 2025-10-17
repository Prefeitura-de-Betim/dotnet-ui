using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public enum SeparatorOrientation
{
    Horizontal,
    Vertical
}

public class DSeparatorBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public SeparatorOrientation Orientation { get; set; } = SeparatorOrientation.Horizontal;
    [Parameter] public bool Decorative { get; set; } = true;
    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "shrink-0 bg-border",
        Orientation == SeparatorOrientation.Horizontal ? "h-[1px] w-full" : "h-full w-[1px]",
        Class
    );
}
