using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DResizablePanelBase : ComponentBase
{
    [CascadingParameter] public DResizableBase? Resizable { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public double DefaultSize { get; set; } = 50;
    [Parameter] public double? MinSize { get; set; }
    [Parameter] public double? MaxSize { get; set; }
    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "relative",
        Class
    );

    protected string Style => Resizable?.Direction == "vertical"
        ? $"height: {DefaultSize}%"
        : $"width: {DefaultSize}%";
}
