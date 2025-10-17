using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

public class DCommandInputBase : ComponentBase
{
    [CascadingParameter] public DCommandBase? Command { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter] public string Placeholder { get; set; } = "Type a command or search...";
    [Parameter] public string? Class { get; set; }

    protected string ComputedClass => VariantUtility.Cn(
        "flex h-11 w-full rounded-md bg-transparent py-3 text-sm outline-none",
        "placeholder:text-muted-foreground disabled:cursor-not-allowed disabled:opacity-50",
        Class
    );

    protected async Task HandleInput(ChangeEventArgs e)
    {
        if (Command != null)
        {
            await Command.SetSearchValue(e.Value?.ToString() ?? string.Empty);
        }
    }
}
