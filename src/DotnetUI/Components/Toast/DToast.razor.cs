using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;
using TailwindMerge;

namespace DotnetUI.Components;

/// <summary>
/// Base class for toast components providing two-way binding support.
/// </summary>
public class DToastBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public bool Open { get; set; }
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }
    [Parameter] public DToastVariant Variant { get; set; } = DToastVariant.Default;
    [Parameter] public DToastPosition Position { get; set; } = DToastPosition.BottomRight;
    [Parameter] public int Duration { get; set; } = 5000;
    [Parameter] public string? Class { get; set; }
    [Parameter] public string? Style { get; set; }

    protected ElementClass VariantClass =>
        ElementClass.Create()
            .Add("bg-card text-card-foreground border-border", Variant is DToastVariant.Default)
            .Add("destructive border-destructive/50 text-destructive", Variant is DToastVariant.Destructive);

    protected ElementClass PositionClass =>
        ElementClass.Create()
            .Add("top-0 left-0", Position is DToastPosition.TopLeft)
            .Add("top-0 left-1/2 -translate-x-1/2", Position is DToastPosition.TopCenter)
            .Add("top-0 right-0", Position is DToastPosition.TopRight)
            .Add("bottom-0 left-0", Position is DToastPosition.BottomLeft)
            .Add("bottom-0 left-1/2 -translate-x-1/2", Position is DToastPosition.BottomCenter)
            .Add("bottom-0 right-0", Position is DToastPosition.BottomRight);

    protected TwMerge TwMerge { get; } = new();

    protected override async Task OnParametersSetAsync()
    {
        if (Open && Duration > 0)
        {
            await Task.Delay(Duration);
            await SetOpen(false);
        }
    }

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
