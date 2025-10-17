using Microsoft.AspNetCore.Components;
using DotnetUI.Utilities;

namespace DotnetUI.Components;

/// <summary>
/// Represents a customizable alert component.
/// </summary>
public partial class DAlert : DComponent
{
    /// <summary>
    /// Gets or sets the variant of the alert, determining its visual style.
    /// </summary>
    [Parameter]
    public DAlertVariant Variant { get; set; } = DAlertVariant.Default;

    /// <summary>
    /// Gets the CSS classes for the alert based on its variant.
    /// </summary>
    private ElementClass VariantClass =>
        ElementClass.Create()
            .Add("relative w-full rounded-lg border px-4 py-3 text-sm grid has-[>svg]:grid-cols-[calc(var(--spacing)*4)_1fr] grid-cols-[0_1fr] has-[>svg]:gap-x-3 gap-y-0.5 items-start [&>svg]:size-4 [&>svg]:translate-y-0.5 [&>svg]:text-current")
            .Add("bg-card text-card-foreground", Variant is DAlertVariant.Default)
            .Add("text-destructive bg-card [&>svg]:text-current *:data-[slot=alert-description]:text-destructive/90", Variant is DAlertVariant.Destructive);
}
