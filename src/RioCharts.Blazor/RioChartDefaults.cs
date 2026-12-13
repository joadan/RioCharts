using System.Globalization;
using RioCharts.Core;
using RioCharts.Core.Data;

namespace RioCharts.Blazor;

/// <summary>
/// Settings shared by charts instead of repeated on each one, e.g.
/// <c>new RioChartDefaults { Culture = new("sv-SE"), TimeZone = "Europe/Stockholm", Height = 260 }</c>. Register them for
/// the whole app in Program.cs with <c>builder.Services.AddRioCharts(defaults)</c> (reaches every render mode), and/or
/// cascade them to part of the app with <c>&lt;CascadingValue Value="defaults" IsFixed="true"&gt;</c> (a cascade does
/// not cross into components with another render mode). Each setting comes from the chart's own parameter, else the
/// cascaded defaults, else the registered ones, else the built-in default; null leaves it to the next. A chart's
/// <c>YAxis</c> replaces the default axis as a whole: write <c>defaults.YAxis with { Title = "kWh" }</c> to change one setting.
/// A non-fixed cascade can be replaced at runtime (e.g. on a language switch) and the charts follow.
/// </summary>
public sealed record RioChartDefaults
{
    /// <summary>Height in pixels. Null: 300.</summary>
    public double? Height { get; init; }

    /// <summary>Culture for labels. Null: the current culture.</summary>
    public CultureInfo? Culture { get; init; }

    /// <summary>Display time zone: "UTC", "local" or an IANA id such as "Europe/Stockholm". Null: times are shown as given.</summary>
    public string? TimeZone { get; init; }

    /// <summary>With a TimeZone: how DateTime values with Kind Unspecified are read.</summary>
    public UnspecifiedTimes? UnspecifiedTimes { get; init; }

    /// <summary>The horizontal axis, e.g. its format.</summary>
    public AxisOptions? XAxis { get; init; }

    /// <summary>The primary vertical axis, e.g. its format or grid lines.</summary>
    public AxisOptions? YAxis { get; init; }

    /// <summary>Legend settings, e.g. <c>new LegendOptions { Position = LegendPosition.Bottom }</c>.</summary>
    public LegendOptions? Legend { get; init; }

    /// <summary>Tooltip settings.</summary>
    public TooltipOptions? Tooltip { get; init; }

    /// <summary>How much every chart moves, e.g. <c>ChartAnimation.None</c>. Null: <see cref="ChartAnimation.Fade"/>.</summary>
    public ChartAnimation? Animation { get; init; }

    /// <summary>
    /// Whether every chart follows the browser's reduced-motion setting. Null: true. False suits an internal app whose
    /// users get the setting from Remote Desktop, a virtual desktop or a group policy rather than by choice.
    /// </summary>
    public bool? RespectReducedMotion { get; init; }

    /// <summary>Keyboard navigation of points. Null: on for charts that are not compact.</summary>
    public bool? KeyboardNavigation { get; init; }

    /// <summary>Extra CSS class on every chart's container.</summary>
    public string? Class { get; init; }

    /// <summary>
    /// Light or dark charts, e.g. <c>ChartTheme.Light</c> in an app without a dark mode. Null: <see cref="ChartTheme.Auto"/>.
    /// </summary>
    public ChartTheme? Theme { get; init; }
}

/// <summary>Whether a chart is drawn in its light or dark colors.</summary>
public enum ChartTheme
{
    /// <summary>
    /// Follows the page: a theme set on the page (<c>data-theme</c>, <c>data-bs-theme</c>, or a class <c>dark</c>,
    /// <c>light</c>, <c>rio-theme-dark</c> or <c>rio-theme-light</c> on an ancestor), else the OS's light or dark setting.
    /// </summary>
    Auto,

    /// <summary>Always the light colors, whatever the page or the OS says.</summary>
    Light,

    /// <summary>Always the dark colors, whatever the page or the OS says.</summary>
    Dark,
}

/// <summary>
/// How much a chart moves. With reduced motion, nothing moves but the <see cref="Entry"/> fade, unless
/// <c>RespectReducedMotion</c> is false.
/// </summary>
public enum ChartAnimation
{
    /// <summary>Nothing moves: no fades, no transitions.</summary>
    None,

    /// <summary>
    /// A series fades in when it appears: when the chart is first drawn, and when a series is added or shown again
    /// from the legend. The tooltip, buttons and dimmed series fade. Data changes,
    /// zoom and streaming are drawn at once.
    /// </summary>
    Fade,

    /// <summary>
    /// <see cref="Fade"/>, and a series moves in when it appears (the chart is first drawn, a series is added or shown
    /// again from the legend): bars and columns grow from the zero
    /// line, lines, areas and points are drawn from left to right, pies and radial bars turn in, radar shapes grow
    /// out from the center. Other charts fade. With reduced motion, the series only fade in.
    /// </summary>
    Entry,
}
