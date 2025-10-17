using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

public class DTooltipProviderBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
}
