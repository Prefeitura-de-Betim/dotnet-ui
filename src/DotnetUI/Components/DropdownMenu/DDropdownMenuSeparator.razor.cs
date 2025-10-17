using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DDropdownMenuSeparatorBase : ComponentBase
{
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "-mx-1 my-1 h-px bg-muted",
        Class
    );
}
