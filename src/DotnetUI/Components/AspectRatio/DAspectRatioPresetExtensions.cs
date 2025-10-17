// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

namespace DotnetUI.Components;

/// <summary>
/// Provides extension methods for the <see cref="DAspectRatioPreset"/> enum.
/// </summary>
public static class DAspectRatioPresetExtensions
{
    /// <summary>
    /// Gets the aspect ratio value for a given <see cref="DAspectRatioPreset"/>.
    /// </summary>
    /// <param name="preset">The aspect ratio preset.</param>
    /// <param name="customWidth">The custom width, used when the preset is <see cref="DAspectRatioPreset.Custom"/>.</param>
    /// <param name="customHeight">The custom height, used when the preset is <see cref="DAspectRatioPreset.Custom"/>.</param>
    /// <returns>The aspect ratio as a double.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the preset is not a valid <see cref="DAspectRatioPreset"/> value.</exception>
    public static double GetRatio(this DAspectRatioPreset preset, double customWidth, double customHeight)
    {
        return 100 / preset switch
        {
            DAspectRatioPreset.Widescreen => 16d / 9d,
            DAspectRatioPreset.Standard => 4d / 3d,
            DAspectRatioPreset.Square => 1d / 1d,
            DAspectRatioPreset.Portrait => 9d / 16d,
            DAspectRatioPreset.Panorama => 21d / 9d,
            DAspectRatioPreset.Custom => customWidth / customHeight,
            _ => throw new ArgumentOutOfRangeException(nameof(preset))
        };
    }
}
