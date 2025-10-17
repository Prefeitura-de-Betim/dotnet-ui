using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DAccordionTriggerBase : ComponentBase
{
    [CascadingParameter] public DAccordionItemBase? AccordionItem { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "flex flex-1 items-center justify-between py-4 font-medium transition-all hover:underline",
        "[&[data-state=open]>svg]:rotate-180",
        Class
    );

    protected string IconClass => VariantUtility.Cn(
        "h-4 w-4 shrink-0 transition-transform duration-200",
        AccordionItem?.IsOpen == true ? "rotate-180" : ""
    );

    protected async Task HandleClick()
    {
        if (AccordionItem != null)
        {
            await AccordionItem.Toggle();
        }
    }
}
