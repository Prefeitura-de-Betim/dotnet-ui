using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DInputGroup : DComponent
{
    private string GetElementClass() => TwMerge.Merge("flex w-full items-center gap-2", Class);
}
