using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DDialogTriggerBase : ComponentBase
{
    [CascadingParameter] public DDialogBase? Dialog { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected async Task HandleClick()
    {
        if (Dialog != null)
        {
            await Dialog.ToggleOpen();
        }
    }
}
