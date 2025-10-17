using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DResizableHandleBase : ComponentBase
{
    [CascadingParameter] public DResizableBase? Resizable { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "relative flex items-center justify-center bg-border",
        Resizable?.Direction == "vertical" ? "h-px w-full cursor-row-resize" : "w-px h-full cursor-col-resize",
        "after:absolute after:inset-0 after:z-10",
        Resizable?.Direction == "vertical" ? "after:h-1 after:-translate-y-1/2" : "after:w-1 after:-translate-x-1/2",
        "focus-visible:outline-none focus-visible:ring-1 focus-visible:ring-ring focus-visible:ring-offset-1",
        "[&[data-panel-resize-handle-enabled]]:hover:bg-accent",
        Class
    );

    protected string IndicatorClass => VariantUtility.Cn(
        "z-10 flex items-center justify-center rounded-sm border bg-border",
        Resizable?.Direction == "vertical" ? "h-3 w-8" : "h-8 w-3"
    );
}
