// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace DotnetUI.Utilities;

/// <summary>
/// Represents a utility class for building and managing CSS style strings for HTML elements.
/// </summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed class ElementStyle
{
    private readonly StringBuilder _builder;

    /// <summary>
    /// Initializes a new instance of the <see cref="ElementStyle"/> class.
    /// </summary>
    private ElementStyle()
    {
        _builder = new StringBuilder();
    }

    /// <summary>
    /// Creates a new instance of the <see cref="ElementStyle"/> class.
    /// </summary>
    /// <returns>A new instance of the <see cref="ElementStyle"/> class.</returns>
    public static ElementStyle Create()
    {
        return new ElementStyle();
    }

    /// <summary>
    /// Adds a CSS style string to the style string.
    /// </summary>
    /// <param name="value">The CSS style string to add.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            _builder.Append(value[^1] is ';' ? value : string.Concat(value, ';'));
        return this;
    }

    /// <summary>
    /// Adds a formatted CSS style string to the style string.
    /// </summary>
    /// <param name="value">The composite format string.</param>
    /// <param name="args">An array of objects to format.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? value, params object?[] args)
    {
        if (!string.IsNullOrWhiteSpace(value))
            _builder.AppendFormat(value[^1] is ';' ? value : string.Concat(value, ';'), args);
        return this;
    }

    /// <summary>
    /// Adds a CSS style string to the style string if the specified condition is true.
    /// </summary>
    /// <param name="value">The CSS style string to add.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string? value, bool when)
    {
        return when ? Add(value) : this;
    }

    /// <summary>
    /// Adds a formatted CSS style string to the style string if the specified condition is true.
    /// </summary>
    /// <param name="value">The composite format string.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <param name="args">An array of objects to format.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? value, bool when, params object?[] args)
    {
        return when ? Add(value, args) : this;
    }

    /// <summary>
    /// Adds a CSS style string to the style string if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">The CSS style string to add.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string? value, Func<bool> when)
    {
        return when() ? Add(value) : this;
    }

    /// <summary>
    /// Adds a formatted CSS style string to the style string if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">The composite format string.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <param name="args">An array of objects to format.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? value, Func<bool> when, params object?[] args)
    {
        return when() ? Add(value, args) : this;
    }

    /// <summary>
    /// Adds a CSS style string to the style string using a function that provides the value.
    /// </summary>
    /// <param name="value">A function that returns the CSS style string to add.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(Func<string?> value)
    {
        return Add(value());
    }

    /// <summary>
    /// Adds a CSS style string to the style string using a function that provides the value, if the specified condition is true.
    /// </summary>
    /// <param name="value">A function that returns the CSS style string to add.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(Func<string?> value, bool when)
    {
        return when ? Add(value()) : this;
    }

    /// <summary>
    /// Adds a CSS style string to the style string using a function that provides the value, if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">A function that returns the CSS style string to add.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(Func<string?> value, Func<bool> when)
    {
        return when() ? Add(value()) : this;
    }

    /// <summary>
    /// Adds a CSS property and its value to the style string.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">The CSS property value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string property, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            _builder
                .Append(property)
                .Append(':')
                .Append(value)
                .Append(';');
        return this;
    }

    /// <summary>
    /// Adds a CSS property and a formatted value to the style string.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">The composite format string for the property value.</param>
    /// <param name="args">An array of objects to format into the composite format string.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string property, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? value, params object?[] args)
    {
        if (!string.IsNullOrWhiteSpace(value))
            _builder
                .Append(property)
                .Append(':')
                .AppendFormat(value, args)
                .Append(';');
        return this;
    }

    /// <summary>
    /// Adds a CSS property and its value to the style string if the specified condition is true.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">The CSS property value.</param>
    /// <param name="when">A boolean indicating whether to add the property and value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string property, string? value, bool when)
    {
        return when ? Add(property, value) : this;
    }

    /// <summary>
    /// Adds a CSS property and a formatted value to the style string if the specified condition is true.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">The composite format string for the property value.</param>
    /// <param name="when">A boolean indicating whether to add the property and value.</param>
    /// <param name="args">An array of objects to format into the composite format string.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string property, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? value, bool when, params object?[] args)
    {
        return when ? Add(property, value, args) : this;
    }

    /// <summary>
    /// Adds a CSS property and its value to the style string if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">The CSS property value.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the property and value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string property, string? value, Func<bool> when)
    {
        return when() ? Add(property, value) : this;
    }

    /// <summary>
    /// Adds a CSS property and a formatted value to the style string if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">The composite format string for the property value.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the property and value.</param>
    /// <param name="args">An array of objects to format into the composite format string.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string property, [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? value, Func<bool> when, params object?[] args)
    {
        return when() ? Add(property, value, args) : this;
    }

    /// <summary>
    /// Adds a CSS property and its value to the style string using a function that provides the value.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">A function that returns the CSS property value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string property, Func<string?> value)
    {
        return Add(property, value());
    }

    /// <summary>
    /// Adds a CSS property and its value to the style string using a function that provides the value, if the specified condition is true.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">A function that returns the CSS property value.</param>
    /// <param name="when">A boolean indicating whether to add the property and value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string property, Func<string?> value, bool when)
    {
        return when ? Add(property, value()) : this;
    }

    /// <summary>
    /// Adds a CSS property and its value to the style string using a function that provides the value, if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">A function that returns the CSS property value.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the property and value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(string property, Func<string?> value, Func<bool> when)
    {
        return when() ? Add(property, value()) : this;
    }

    /// <summary>
    /// Adds another <see cref="ElementStyle"/> instance to the style string.
    /// </summary>
    /// <param name="value">The <see cref="ElementStyle"/> instance to add.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(ElementStyle? value)
    {
        return value is not null ? Add(value.ToString()) : this;
    }

    /// <summary>
    /// Adds another <see cref="ElementStyle"/> instance to the style string if the specified condition is true.
    /// </summary>
    /// <param name="value">The <see cref="ElementStyle"/> instance to add.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(ElementStyle? value, bool when)
    {
        return when ? Add(value) : this;
    }

    /// <summary>
    /// Adds another <see cref="ElementStyle"/> instance to the style string if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">The <see cref="ElementStyle"/> instance to add.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(ElementStyle? value, Func<bool> when)
    {
        return when() ? Add(value) : this;
    }

    /// <summary>
    /// Adds another <see cref="ElementStyle"/> instance to the style string using a function that provides the value.
    /// </summary>
    /// <param name="value">A function that returns the <see cref="ElementStyle"/> instance to add.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(Func<ElementStyle?> value)
    {
        return Add(value());
    }

    /// <summary>
    /// Adds another <see cref="ElementStyle"/> instance to the style string using a function that provides the value, if the specified condition is true.
    /// </summary>
    /// <param name="value">A function that returns the <see cref="ElementStyle"/> instance to add.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(Func<ElementStyle?> value, bool when)
    {
        return when ? Add(value()) : this;
    }

    /// <summary>
    /// Adds another <see cref="ElementStyle"/> instance to the style string using a function that provides the value, if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">A function that returns the <see cref="ElementStyle"/> instance to add.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(Func<ElementStyle?> value, Func<bool> when)
    {
        return when() ? Add(value()) : this;
    }

    /// <summary>
    /// Adds a CSS style string from the provided attributes dictionary to the style string.
    /// If the dictionary contains a valid "style" entry, it is added to the style string.
    /// Optionally, the "style" entry can be removed from the dictionary after being added.
    /// </summary>
    /// <param name="attributes">A dictionary of attributes where the "style" key may contain a CSS style string.</param>
    /// <param name="consume">A boolean indicating whether to remove the "style" entry from the dictionary after adding it.</param>
    /// <returns>The current <see cref="ElementStyle"/> instance.</returns>
    public ElementStyle Add(IDictionary<string, object>? attributes, bool consume = false)
    {
        if (attributes is null || !attributes.TryGetValue("style", out var styleValue) || styleValue is not string styleString || string.IsNullOrWhiteSpace(styleString))
            return this;

        if (consume)
            attributes.Remove("style");

        return Add(styleString);
    }

    /// <summary>
    /// Returns the constructed style string.
    /// </summary>
    /// <returns>The constructed style string.</returns>
    public override string ToString()
    {
        return _builder.ToString();
    }

    /// <summary>
    /// Implicitly converts an <see cref="ElementStyle"/> instance to its string representation.
    /// </summary>
    /// <param name="style">The <see cref="ElementStyle"/> instance to convert.</param>
    /// <returns>The string representation of the <see cref="ElementStyle"/> instance.</returns>
    public static implicit operator string(ElementStyle style)
    {
        return style.ToString();
    }
}
