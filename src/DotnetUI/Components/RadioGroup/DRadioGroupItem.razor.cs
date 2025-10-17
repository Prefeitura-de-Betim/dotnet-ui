using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DRadioGroupItemBase : ComponentBase
{
    [CascadingParameter] public DRadioGroupBase? RadioGroup { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public string? Value { get; set; }
    [Parameter] public bool Disabled { get; set; }
    [Parameter] public string? Class { get; set; }

    protected bool IsChecked => RadioGroup?.Value == Value;

    protected string ComputedClass => VariantUtility.Cn(
        "aspect-square h-4 w-4 rounded-full border border-primary text-primary ring-offset-background",
        "focus:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2",
        "disabled:cursor-not-allowed disabled:opacity-50",
        Class
    );

    protected async Task HandleClick()
    {
        if (!Disabled && RadioGroup != null && Value != null)
        {
            await RadioGroup.SetValue(Value);
        }
    }
}
