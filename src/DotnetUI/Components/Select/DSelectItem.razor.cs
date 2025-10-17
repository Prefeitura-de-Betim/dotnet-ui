using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DSelectItemBase : ComponentBase
{
    [CascadingParameter] public DSelectBase? Select { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Value { get; set; }
    [Parameter] public string? Class { get; set; }

    protected bool IsSelected => Select?.Value == Value;

    protected string ComputedClass => VariantUtility.Cn(
        "relative flex w-full cursor-default select-none items-center rounded-sm py-1.5 pl-8 pr-2 text-sm outline-none",
        "focus:bg-accent focus:text-accent-foreground",
        "data-[disabled]:pointer-events-none data-[disabled]:opacity-50",
        Class
    );

    protected async Task HandleClick()
    {
        if (Select != null && Value != null)
        {
            await Select.SetValue(Value);
        }
    }
}
