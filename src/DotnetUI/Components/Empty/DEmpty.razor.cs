using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DEmpty : DComponentBase
{
    [Parameter] public RenderFragment? IconContent { get; set; }
    [Parameter] public string? Title { get; set; }
    [Parameter] public string? Description { get; set; }
    [Parameter] public RenderFragment? ActionContent { get; set; }

    private string GetElementClass() => TwMerge.Merge("w-full", Class);
}
