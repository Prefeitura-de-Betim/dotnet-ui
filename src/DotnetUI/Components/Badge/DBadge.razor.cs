using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

/// <summary>
/// Represents a badge component.
/// </summary>
public partial class DBadge : DComponent
{
    /// <summary>
    /// Gets or sets the variant of the badge, determining its visual style.
    /// </summary>
    [Parameter]
    public DBadgeVariant Variant { get; set; } = DBadgeVariant.Default;

    /// <summary>
    /// Gets the CSS class for the badge based on its variant, applying appropriate styles.
    /// </summary>
    private ElementClass VariantClass =>
        ElementClass.Create()
            .Add("inline-flex items-center justify-center rounded-md border px-2 py-0.5 text-xs font-medium w-fit whitespace-nowrap shrink-0 [&>svg]:size-3 gap-1 [&>svg]:pointer-events-none focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive transition-[color,box-shadow] overflow-hidden")
            .Add("border-transparent bg-primary text-primary-foreground [a&]:hover:bg-primary/90", Variant is DBadgeVariant.Default)
            .Add("border-transparent bg-secondary text-secondary-foreground [a&]:hover:bg-secondary/90", Variant is DBadgeVariant.Secondary)
            .Add("border-transparent bg-destructive text-white [a&]:hover:bg-destructive/90 focus-visible:ring-destructive/20 dark:focus-visible:ring-destructive/40 dark:bg-destructive/60", Variant is DBadgeVariant.Destructive)
            .Add("text-foreground [a&]:hover:bg-accent [a&]:hover:text-accent-foreground", Variant is DBadgeVariant.Outline);
}
