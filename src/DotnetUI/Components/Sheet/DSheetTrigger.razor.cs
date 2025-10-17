using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

public class DSheetTriggerBase : ComponentBase
{
    [CascadingParameter] public DSheetBase? Sheet { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected async Task HandleClick()
    {
        if (Sheet != null)
        {
            await Sheet.ToggleOpen();
        }
    }
}
