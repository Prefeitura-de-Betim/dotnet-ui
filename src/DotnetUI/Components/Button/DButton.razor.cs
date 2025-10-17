using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

/// <summary>
/// Represents a customizable button component.
/// </summary>
public partial class DButton : DComponent
{
    /// <summary>
    /// Gets or sets the variant of the button, determining its visual style.
    /// </summary>
    [Parameter]
    public DButtonVariant Variant { get; set; } = DButtonVariant.Default;

    /// <summary>
    /// Gets or sets the size variant of the button, determining its dimensions.
    /// </summary>
    [Parameter]
    public DButtonSizeVariant SizeVariant { get; set; } = DButtonSizeVariant.Default;

    /// <summary>
    /// Gets or sets the type of the button, such as Button, Reset, or Submit.
    /// </summary>
    [Parameter]
    public DButtonType Type { get; set; } = DButtonType.Button;

    /// <summary>
    /// Gets or sets a value indicating whether the button is disabled.
    /// </summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets the callback to invoke when the button is clicked.
    /// </summary>
    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    /// <summary>
    /// Gets the CSS classes for the button based on its variant.
    /// </summary>
    private ElementClass VariantClasses =>
        ElementClass.Create()
            .Add("inline-flex items-center justify-center gap-2 whitespace-nowrap rounded-md text-sm font-medium transition-all disabled:pointer-events-none disabled:opacity-50 [&_svg]:pointer-events-none [&_svg:not([class*='size-'])]:size-4 shrink-0 [&_svg]:shrink-0 outline-none focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive")
            .Add("bg-primary text-primary-foreground shadow-xs hover:bg-primary/90", Variant is DButtonVariant.Default)
            .Add("bg-destructive text-white shadow-xs hover:bg-destructive/90 focus-visible:ring-destructive/20 dark:focus-visible:ring-destructive/40 dark:bg-destructive/60", Variant is DButtonVariant.Destructive)
            .Add("border bg-background shadow-xs hover:bg-accent hover:text-accent-foreground dark:bg-input/30 dark:border-input dark:hover:bg-input/50", Variant is DButtonVariant.Outline)
            .Add("bg-secondary text-secondary-foreground shadow-xs hover:bg-secondary/80", Variant is DButtonVariant.Secondary)
            .Add("hover:bg-accent hover:text-accent-foreground dark:hover:bg-accent/50", Variant is DButtonVariant.Ghost)
            .Add("text-primary underline-offset-4 hover:underline", Variant is DButtonVariant.Link);

    /// <summary>
    /// Gets the CSS classes for the button based on its size variant.
    /// </summary>
    private ElementClass SizeVariantClasses =>
        ElementClass.Create()
            .Add("h-9 px-4 py-2 has-[>svg]:px-3", SizeVariant is DButtonSizeVariant.Default)
            .Add("h-8 rounded-md gap-1.5 px-3 has-[>svg]:px-2.5", SizeVariant is DButtonSizeVariant.Small)
            .Add("h-10 rounded-md px-6 has-[>svg]:px-4", SizeVariant is DButtonSizeVariant.Large)
            .Add("size-9", SizeVariant is DButtonSizeVariant.Icon);

    /// <summary>
    /// Handles the click event for the button.
    /// </summary>
    /// <param name="args">The mouse event arguments.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private Task OnClickHandler(MouseEventArgs args)
    {
        return OnClick.HasDelegate ? OnClick.InvokeAsync(args) : Task.CompletedTask;
    }
}
