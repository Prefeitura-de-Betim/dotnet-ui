using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DSidebarContent : DComponent
{
    private string GetElementClass() => TwMerge.Merge("flex flex-1 flex-col gap-2 overflow-y-auto p-4", Class);
}
