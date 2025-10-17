// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

namespace DotnetUI.Components;

/// <summary>
/// Represents predefined aspect ratio presets.
/// </summary>
public enum DAspectRatioPreset
{
    /// <summary>
    /// A widescreen aspect ratio, typically 16:9.
    /// </summary>
    Widescreen,

    /// <summary>
    /// A standard aspect ratio, typically 4:3.
    /// </summary>
    Standard,

    /// <summary>
    /// A square aspect ratio, typically 1:1.
    /// </summary>
    Square,

    /// <summary>
    /// A portrait aspect ratio, typically 9:16.
    /// </summary>
    Portrait,

    /// <summary>
    /// A panorama aspect ratio, typically 21:9.
    /// </summary>
    Panorama,

    /// <summary>
    /// A custom aspect ratio defined by the user.
    /// </summary>
    Custom
}
