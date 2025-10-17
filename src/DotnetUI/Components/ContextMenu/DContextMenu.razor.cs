using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace DotnetUI.Components;

public class DContextMenuBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public bool Open { get; set; }
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    public async Task SetOpen(bool open)
    {
        Open = open;
        await OpenChanged.InvokeAsync(open);
    }

    protected async Task HandleContextMenu(MouseEventArgs e)
    {
        await SetOpen(true);
    }
}
