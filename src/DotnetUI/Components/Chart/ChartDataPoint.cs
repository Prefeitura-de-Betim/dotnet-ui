// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

namespace DotnetUI.Components;

/// <summary>
/// Represents a single data point in a chart
/// </summary>
public class ChartDataPoint
{
    /// <summary>
    /// The label for this data point (e.g., month name, category)
    /// </summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// Values for each series at this data point
    /// Key is the series name, Value is the numeric value
    /// </summary>
    public Dictionary<string, double> Values { get; set; } = new();
}
