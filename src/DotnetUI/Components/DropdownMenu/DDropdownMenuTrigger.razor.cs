using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

public class DDropdownMenuTriggerBase : ComponentBase
{
    [CascadingParameter] public DDropdownMenuBase? DropdownMenu { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected async Task HandleClick()
    {
        if (DropdownMenu != null)
        {
            await DropdownMenu.ToggleOpen();
        }
    }
}
