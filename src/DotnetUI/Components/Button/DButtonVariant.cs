// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

namespace DotnetUI.Components;

/// <summary>
/// Represents the different variants of a button.
/// </summary>
public enum DButtonVariant
{
    /// <summary>
    /// The default button variant.
    /// </summary>
    Default,

    /// <summary>
    /// The destructive button variant, typically used for actions with negative consequences.
    /// </summary>
    Destructive,

    /// <summary>
    /// The outline button variant, styled with an outline instead of a solid background.
    /// </summary>
    Outline,

    /// <summary>
    /// The secondary button variant, used for less prominent actions.
    /// </summary>
    Secondary,

    /// <summary>
    /// The ghost button variant, styled with minimal visual emphasis.
    /// </summary>
    Ghost,

    /// <summary>
    /// The link button variant, styled to look like a hyperlink.
    /// </summary>
    Link
}
