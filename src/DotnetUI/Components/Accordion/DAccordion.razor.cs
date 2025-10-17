using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DAccordionBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Value { get; set; }
    [Parameter] public EventCallback<string> ValueChanged { get; set; }
    [Parameter] public bool Collapsible { get; set; } = true;
    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "w-full",
        Class
    );

    public async Task SetValue(string value)
    {
        if (Collapsible && Value == value)
        {
            Value = string.Empty;
        }
        else
        {
            Value = value;
        }
        await ValueChanged.InvokeAsync(Value);
    }

    public bool IsItemOpen(string itemValue) => Value == itemValue;
}
