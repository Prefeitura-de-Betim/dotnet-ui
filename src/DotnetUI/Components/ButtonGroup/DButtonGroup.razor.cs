using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DButtonGroup : DComponent
{
    [Parameter] public DButtonGroupOrientation Orientation { get; set; } = DButtonGroupOrientation.Horizontal;

    private string GetOrientationClass() => Orientation switch
    {
        DButtonGroupOrientation.Horizontal => "flex-row",
        DButtonGroupOrientation.Vertical => "flex-col",
        _ => "flex-row"
    };

    private string GetElementClass() => TwMerge.Merge(
        "inline-flex",
        GetOrientationClass(),
        "[&>*:not(:first-child):not(:last-child)]:rounded-none",
        Orientation == DButtonGroupOrientation.Horizontal
            ? "[&>*:first-child]:rounded-r-none [&>*:last-child]:rounded-l-none [&>*:not(:last-child)]:-mr-px"
            : "[&>*:first-child]:rounded-b-none [&>*:last-child]:rounded-t-none [&>*:not(:last-child)]:-mb-px flex-col",
        Class
    );
}
