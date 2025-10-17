using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DAccordionItemBase : ComponentBase
{
    [CascadingParameter] public DAccordionBase? Accordion { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Value { get; set; }
    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "border-b",
        Class
    );

    public bool IsOpen => Accordion?.IsItemOpen(Value ?? string.Empty) ?? false;

    public async Task Toggle()
    {
        if (Accordion != null && Value != null)
        {
            await Accordion.SetValue(Value);
        }
    }
}
