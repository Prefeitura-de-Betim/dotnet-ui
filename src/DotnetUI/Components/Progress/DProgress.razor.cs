using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DProgressBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public double Value { get; set; } = 0;
    [Parameter] public string? Class { get; set; }

    protected string ContainerClass => VariantUtility.Cn(
        "relative h-4 w-full overflow-hidden rounded-full bg-secondary",
        Class
    );

    protected string IndicatorClass => "h-full w-full flex-1 bg-primary transition-all";
}
