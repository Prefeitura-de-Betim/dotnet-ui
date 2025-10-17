using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DSpinner : DComponent
{
    [Parameter] public DSpinnerSize Size { get; set; } = DSpinnerSize.Default;
    [Parameter] public string? Label { get; set; }

    private string GetSizeClass() => Size switch
    {
        DSpinnerSize.Small => "h-4 w-4",
        DSpinnerSize.Default => "h-6 w-6",
        DSpinnerSize.Large => "h-8 w-8",
        _ => "h-6 w-6"
    };

    private string GetElementClass() => TwMerge.Merge(
        "inline-flex items-center justify-center",
        GetSizeClass(),
        Class
    );
}
