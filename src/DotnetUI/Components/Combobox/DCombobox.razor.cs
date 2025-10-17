using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DComboboxBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Value { get; set; }
    [Parameter] public EventCallback<string> ValueChanged { get; set; }
    [Parameter] public bool Open { get; set; }
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }
    [Parameter] public string? SearchValue { get; set; }
    [Parameter] public EventCallback<string> SearchValueChanged { get; set; }
    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "relative",
        Class
    );

    public async Task SetValue(string value)
    {
        Value = value;
        await ValueChanged.InvokeAsync(value);
        await SetOpen(false);
    }

    public async Task SetOpen(bool open)
    {
        Open = open;
        await OpenChanged.InvokeAsync(open);
    }

    public async Task SetSearchValue(string value)
    {
        SearchValue = value;
        await SearchValueChanged.InvokeAsync(value);
    }
}
