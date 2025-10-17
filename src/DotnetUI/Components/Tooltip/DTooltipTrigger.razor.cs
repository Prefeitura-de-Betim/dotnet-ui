using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

public class DTooltipTriggerBase : ComponentBase
{
    [CascadingParameter] public DTooltipBase? Tooltip { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected async Task HandleMouseEnter()
    {
        if (Tooltip != null)
        {
            await Tooltip.SetOpen(true);
        }
    }

    protected async Task HandleMouseLeave()
    {
        if (Tooltip != null)
        {
            await Tooltip.SetOpen(false);
        }
    }
}
