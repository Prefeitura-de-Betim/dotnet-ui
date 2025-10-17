using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public partial class DKbd : DComponent
{
    [Parameter] public DKbdSize Size { get; set; } = DKbdSize.Default;

    private string GetSizeClass() => Size switch
    {
        DKbdSize.Small => "h-4 text-[9px] px-1",
        DKbdSize.Default => "h-5 text-[10px] px-1.5",
        DKbdSize.Large => "h-6 text-xs px-2",
        _ => "h-5 text-[10px] px-1.5"
    };

    private string GetElementClass() => TwMerge.Merge(
        "pointer-events-none inline-flex select-none items-center gap-1 rounded border bg-muted font-mono font-medium text-muted-foreground opacity-100",
        GetSizeClass(),
        Class
    );
}
