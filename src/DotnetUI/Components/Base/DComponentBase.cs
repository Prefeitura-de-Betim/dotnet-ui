// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using DotnetUI.Utilities;
using TailwindMerge;

namespace DotnetUI.Components;

/// <summary>
/// Represents the base class for DotnetUI components.
/// </summary>
public abstract class DComponentBase : ComponentBase
{
    /// <summary>
    /// Gets or sets the JavaScript runtime for interop calls.
    /// This property is injected and must not be null.
    /// </summary>
    [Inject]
    [NotNull]
    protected IJSRuntime? JsRuntime { get; set; }

    /// <summary>
    /// Gets or sets the TailwindMerge utility for merging Tailwind CSS classes.
    /// This property is injected and must not be null.
    /// </summary>
    [Inject]
    [NotNull]
    protected TwMerge? TwMerge { get; set; }

    /// <summary>
    /// Gets or sets the CSS class string for the component.
    /// </summary>
    [Parameter]
    public string? Class { get; set; }

    /// <summary>
    /// Gets or sets the inline CSS style string for the component.
    /// </summary>
    [Parameter]
    public string? Style { get; set; }

    /// <summary>
    /// Gets or sets additional attributes that are not explicitly defined as parameters.
    /// These attributes are captured and passed to the component.
    /// </summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? UserAttributes { get; set; }
}
