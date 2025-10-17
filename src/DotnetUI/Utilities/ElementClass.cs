// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace DotnetUI.Utilities;

/// <summary>
/// Represents a utility class for building and managing CSS class strings for HTML elements.
/// </summary>
[DebuggerDisplay("{ToString(),nq}")]
public sealed class ElementClass
{
    private readonly StringBuilder _builder;

    /// <summary>
    /// Initializes a new instance of the <see cref="ElementClass"/> class.
    /// </summary>
    private ElementClass()
    {
        _builder = new StringBuilder();
    }

    /// <summary>
    /// Creates a new instance of the <see cref="ElementClass"/> class with no initial value.
    /// </summary>
    /// <returns>A new instance of the <see cref="ElementClass"/> class.</returns>
    public static ElementClass Create()
    {
        return new ElementClass();
    }

    /// <summary>
    /// Adds a string value to the class string.
    /// </summary>
    /// <param name="value">The value to add.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            _builder
                .Append(value)
                .Append(' ');
        return this;
    }

    /// <summary>
    /// Adds a formatted string value to the class string.
    /// </summary>
    /// <param name="value">The composite format string.</param>
    /// <param name="args">An array of objects to format.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? value, params object?[] args)
    {
        if (!string.IsNullOrWhiteSpace(value))
            _builder
                .AppendFormat(value, args)
                .Append(' ');
        return this;
    }

    /// <summary>
    /// Adds a string value to the class string if the specified condition is true.
    /// </summary>
    /// <param name="value">The value to add.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(string? value, bool when)
    {
        return when ? Add(value) : this;
    }

    /// <summary>
    /// Adds a formatted string value to the class string if the specified condition is true.
    /// </summary>
    /// <param name="value">The composite format string.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <param name="args">An array of objects to format.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? value, bool when, params object?[] args)
    {
        return when ? Add(value, args) : this;
    }

    /// <summary>
    /// Adds a string value to the class string if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">The value to add.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(string? value, Func<bool> when)
    {
        return when() ? Add(value) : this;
    }

    /// <summary>
    /// Adds a formatted string value to the class string if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">The composite format string.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <param name="args">An array of objects to format.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? value, Func<bool> when, params object?[] args)
    {
        return when() ? Add(value, args) : this;
    }

    /// <summary>
    /// Adds a string value to the class string using a function that provides the value.
    /// </summary>
    /// <param name="value">A function that returns the value to add.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(Func<string?> value)
    {
        return Add(value());
    }

    /// <summary>
    /// Adds a string value to the class string using a function that provides the value, if the specified condition is true.
    /// </summary>
    /// <param name="value">A function that returns the value to add.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(Func<string?> value, bool when)
    {
        return when ? Add(value()) : this;
    }

    /// <summary>
    /// Adds a string value to the class string using a function that provides the value, if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">A function that returns the value to add.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(Func<string?> value, Func<bool> when)
    {
        return when() ? Add(value()) : this;
    }

    /// <summary>
    /// Adds another <see cref="ElementClass"/> instance to the class string.
    /// </summary>
    /// <param name="value">The <see cref="ElementClass"/> instance to add.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(ElementClass? value)
    {
        return value is null ? this : Add(value.ToString());
    }

    /// <summary>
    /// Adds another <see cref="ElementClass"/> instance to the class string if the specified condition is true.
    /// </summary>
    /// <param name="value">The <see cref="ElementClass"/> instance to add.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(ElementClass? value, bool when)
    {
        return when ? Add(value) : this;
    }

    /// <summary>
    /// Adds another <see cref="ElementClass"/> instance to the class string if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">The <see cref="ElementClass"/> instance to add.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(ElementClass? value, Func<bool> when)
    {
        return when() ? Add(value) : this;
    }

    /// <summary>
    /// Adds another <see cref="ElementClass"/> instance to the class string using a function that provides the value.
    /// </summary>
    /// <param name="value">A function that returns the <see cref="ElementClass"/> instance to add.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(Func<ElementClass?> value)
    {
        return Add(value());
    }

    /// <summary>
    /// Adds another <see cref="ElementClass"/> instance to the class string using a function that provides the value, if the specified condition is true.
    /// </summary>
    /// <param name="value">A function that returns the <see cref="ElementClass"/> instance to add.</param>
    /// <param name="when">A boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(Func<ElementClass?> value, bool when)
    {
        return when ? Add(value()) : this;
    }

    /// <summary>
    /// Adds another <see cref="ElementClass"/> instance to the class string using a function that provides the value, if the specified condition function evaluates to true.
    /// </summary>
    /// <param name="value">A function that returns the <see cref="ElementClass"/> instance to add.</param>
    /// <param name="when">A function that returns a boolean indicating whether to add the value.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(Func<ElementClass?> value, Func<bool> when)
    {
        return when() ? Add(value()) : this;
    }

    /// <summary>
    /// Adds a CSS class string from the provided attributes dictionary to the class string.
    /// If the dictionary contains a valid "class" entry, it is added to the class string.
    /// Optionally, the "class" entry can be removed from the dictionary after being added.
    /// </summary>
    /// <param name="attributes">A dictionary of attributes where the "class" key may contain a CSS class string.</param>
    /// <param name="consume">A boolean indicating whether to remove the "class" entry from the dictionary after adding it.</param>
    /// <returns>The current <see cref="ElementClass"/> instance.</returns>
    public ElementClass Add(IDictionary<string, object>? attributes, bool consume = false)
    {
        if (attributes is null || !attributes.TryGetValue("class", out var classValue) || classValue is not string classString || string.IsNullOrWhiteSpace(classString))
            return this;

        if (consume)
            attributes.Remove("class");

        return Add(classString);
    }

    /// <summary>
    /// Returns the constructed class string.
    /// </summary>
    /// <returns>The constructed class string.</returns>
    public override string ToString()
    {
        if (_builder.Length > 0)
            _builder.Remove(_builder.Length - 1, 1);

        return _builder.ToString();
    }

    /// <summary>
    /// Implicitly converts an <see cref="ElementClass"/> instance to its string representation.
    /// </summary>
    /// <param name="elementClass">The <see cref="ElementClass"/> instance to convert.</param>
    /// <returns>The string representation of the <see cref="ElementClass"/> instance.</returns>
    public static implicit operator string(ElementClass elementClass)
    {
        return elementClass.ToString();
    }
}
