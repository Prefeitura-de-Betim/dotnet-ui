using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

/// <summary>
/// Represents a component for maintaining a specific aspect ratio.
/// </summary>
public partial class DAspectRatio : DComponent
{
    /// <summary>
    /// Gets or sets the aspect ratio preset, determining the predefined ratio to use.
    /// </summary>
    [Parameter]
    public DAspectRatioPreset Preset { get; set; } = DAspectRatioPreset.Widescreen;

    /// <summary>
    /// Gets or sets the custom width for the aspect ratio, used when the preset is set to Custom.
    /// </summary>
    [Parameter]
    public double Width { get; set; }

    /// <summary>
    /// Gets or sets the custom height for the aspect ratio, used when the preset is set to Custom.
    /// </summary>
    [Parameter]
    public double Height { get; set; }

    /// <summary>
    /// Gets the calculated aspect ratio based on the preset or custom dimensions.
    /// </summary>
    private double Ratio =>
        Preset.GetRatio(Width, Height);

    /// <summary>
    /// Validates the parameters when they are set, ensuring that custom dimensions are positive
    /// when the preset is set to Custom.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Thrown when Width or Height is less than or equal to zero while using the Custom preset.
    /// </exception>
    protected override void OnParametersSet()
    {
        if (Preset is not DAspectRatioPreset.Custom)
            return;

        if (Width <= 0 || Height <= 0)
            throw new ArgumentException("Width and Height must be greater than zero when using Custom preset.");
    }
}
