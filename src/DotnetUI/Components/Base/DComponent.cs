// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

using Microsoft.AspNetCore.Components;

namespace DotnetUI.Components;

/// <summary>
/// Represents a base component.
/// </summary>
public abstract class DComponent : DComponentBase
{
    /// <summary>
    /// Gets or sets the child content to be rendered inside the component.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
