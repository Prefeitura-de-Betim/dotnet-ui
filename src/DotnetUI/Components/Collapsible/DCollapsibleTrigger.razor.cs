using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

public class DCollapsibleTriggerBase : ComponentBase
{
    [CascadingParameter] public DCollapsibleBase? Collapsible { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected async Task HandleClick()
    {
        if (Collapsible != null)
        {
            await Collapsible.ToggleOpen();
        }
    }
}
