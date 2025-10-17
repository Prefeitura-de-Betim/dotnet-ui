using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

public class DNavigationMenuItemBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Value { get; set; }
    [Parameter] public bool Open { get; set; }
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    public async Task SetOpen(bool open)
    {
        Open = open;
        await OpenChanged.InvokeAsync(open);
    }

    public async Task ToggleOpen()
    {
        await SetOpen(!Open);
    }
}
