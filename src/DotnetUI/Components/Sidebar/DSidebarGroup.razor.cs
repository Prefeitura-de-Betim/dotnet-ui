using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DSidebarGroup : DComponent
{
    [Parameter] public string? Title { get; set; }

    private string GetElementClass() => TwMerge.Merge("space-y-1", Class);
}
