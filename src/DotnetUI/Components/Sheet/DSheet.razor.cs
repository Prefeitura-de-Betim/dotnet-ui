using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

public class DSheetBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public bool Open { get; set; }
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }
    [Parameter] public string Side { get; set; } = "right"; // "top" | "right" | "bottom" | "left"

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
