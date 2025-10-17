using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

/// <summary>
/// Represents a toggle component.
/// </summary>
public partial class DToggle : DComponent
{
    /// <summary>
    /// Gets or sets the visual variant of the toggle.
    /// </summary>
    [Parameter]
    public DToggleVariant Variant { get; set; } = DToggleVariant.Default;

    /// <summary>
    /// Gets or sets the size variant of the toggle.
    /// </summary>
    [Parameter]
    public DToggleSizeVariant SizeVariant { get; set; } = DToggleSizeVariant.Default;

    /// <summary>
    /// Gets or sets a value indicating whether the toggle is in the "on" state.
    /// </summary>
    [Parameter]
    public bool Toggled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the toggle is disabled.
    /// </summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets the callback to be invoked when the toggle state changes.
    /// </summary>
    [Parameter]
    public EventCallback<bool> OnToggled { get; set; }

    /// <summary>
    /// Gets the CSS class for the toggle based on its variant, applying appropriate styles.
    /// </summary>
    private ElementClass VariantClass =>
        ElementClass.Create()
            .Add("inline-flex items-center justify-center gap-2 rounded-md text-sm font-medium hover:bg-muted hover:text-muted-foreground disabled:pointer-events-none disabled:opacity-50 data-[state=on]:bg-accent data-[state=on]:text-accent-foreground [&_svg]:pointer-events-none [&_svg:not([class*='size-'])]:size-4 [&_svg]:shrink-0 focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] outline-none transition-[color,box-shadow] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive whitespace-nowrap")
            .Add("bg-transparent", Variant is DToggleVariant.Default)
            .Add("border border-input bg-transparent shadow-xs hover:bg-accent hover:text-accent-foreground", Variant is DToggleVariant.Outline);

    /// <summary>
    /// Gets the CSS class for the toggle based on its size variant, applying appropriate styles.
    /// </summary>
    private ElementClass SizeVariantClass =>
        ElementClass.Create()
            .Add("h-9 px-2 min-w-9", SizeVariant is DToggleSizeVariant.Default)
            .Add("h-8 px-1.5 min-w-8", SizeVariant is DToggleSizeVariant.Small)
            .Add("h-10 px-2.5 min-w-10", SizeVariant is DToggleSizeVariant.Large);

    /// <summary>
    /// Handles the toggle state change, updating the state and invoking the callback if set.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private Task OnToggledHandler()
    {
        if (Disabled)
            return Task.CompletedTask;

        Toggled = !Toggled;

        return OnToggled.HasDelegate ? OnToggled.InvokeAsync(Toggled) : Task.CompletedTask;
    }
}
