using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

public class DPopoverTriggerBase : ComponentBase
{
    [CascadingParameter] public DPopoverBase? Popover { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected async Task HandleClick()
    {
        if (Popover != null)
        {
            await Popover.ToggleOpen();
        }
    }
}
