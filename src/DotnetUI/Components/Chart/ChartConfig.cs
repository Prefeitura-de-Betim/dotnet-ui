// Copyright (c) DotnetUI 2025.
// DotnetUI licenses this file to you under the MIT license.
// See the license here https://github.com/DotnetUI/DotnetUI/blob/main/LICENSE.

namespace DotnetUI.Components;

/// <summary>
/// Configuration for a chart series. Defines labels, icons, and color tokens.
/// Inspired by shadcn/ui ChartConfig pattern.
/// </summary>
public class ChartConfig
{
    /// <summary>
    /// Configuration for each data series in the chart
    /// </summary>
    public Dictionary<string, ChartSeriesConfig> Series { get; set; } = new();
}

/// <summary>
/// Configuration for a single chart series
/// </summary>
public class ChartSeriesConfig
{
    /// <summary>
    /// Display label for the series
    /// </summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// CSS color variable or color value (e.g., "hsl(var(--chart-1))" or "#3b82f6")
    /// </summary>
    public string Color { get; set; } = "hsl(var(--chart-1))";

    /// <summary>
    /// Optional icon component type name
    /// </summary>
    public string? Icon { get; set; }
}
