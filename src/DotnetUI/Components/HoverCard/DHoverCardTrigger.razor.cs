using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

public class DHoverCardTriggerBase : ComponentBase
{
    [CascadingParameter] public DHoverCardBase? HoverCard { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected async Task HandleMouseEnter()
    {
        if (HoverCard != null)
        {
            await HoverCard.SetOpen(true);
        }
    }

    protected async Task HandleMouseLeave()
    {
        if (HoverCard != null)
        {
            await HoverCard.SetOpen(false);
        }
    }
}
