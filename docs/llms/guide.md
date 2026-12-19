# RioCharts

> Charts for .NET: line, area, bar, scatter, bubble, pie, donut, radial bar, gauge, bullet, funnel, radar, heatmap, calendar heatmap, box plot, histogram, dumbbell, range bar (timeline), candlestick, waterfall, treemap and world map, interactive in Blazor, as PNG and SVG on the server, and from AI agents. This guide covers the Blazor component, the usual way into an app. The chart is laid out in .NET and rendered as SVG; a small JS module only measures text and handles the pointer. Packages are 1.x (no breaking changes within 1.x) and target .NET 10 (LTS) and .NET 11.

This is the complete guide for coding agents: setup, rules, examples that compile, and every component parameter. Docs with live examples: https://riocharts.com/

## Setup

1. Add the package:

   ```shell
   dotnet add package RioCharts.Blazor
   ```

2. Add two usings to `_Imports.razor`:

   ```razor
   @using RioCharts.Blazor
   @using RioCharts.Core
   ```

3. There are no services to register (`AddRioCharts` is optional, for app-wide defaults) and no script or stylesheet tags: the styles come with the app's `{AssemblyName}.styles.css` bundle (already linked by the Blazor templates) and the JS module loads itself. If the app's `<head>` doesn't link that bundle (some component-library setups leave it out), add `<link rel="stylesheet" href="@Assets["YourApp.styles.css"]" />` with the app's assembly name: without it tooltips show as a black box, series without a `Color` don't show and animations don't run.

4. If the app has no dark mode (the Blazor templates don't), add `builder.Services.AddRioCharts(new RioChartDefaults { Theme = ChartTheme.Light });` to `Program.cs`, with `using RioCharts.Blazor;` at the top (reaches every chart in every render mode; `class="rio-theme-light"` on `<html>` does the same in CSS). Charts follow the OS's light or dark setting, so without it a dark OS gives dark charts with pale text on the app's white page.

Tooltips, zoom, clicks, selection, keyboard navigation and downloads need an interactive page (`@rendermode InteractiveServer`, `InteractiveWebAssembly` or `InteractiveAuto`, or a global interactive render mode). On a static page the chart renders as plain SVG without interaction.

.NET MAUI Blazor Hybrid apps (`dotnet new maui-blazor`) use the same package and usings, nothing else: the chart runs in the app's WebView and is always interactive, so no render mode is needed. Tested on Windows; Android and iOS not yet.

Other packages, only when needed: `RioCharts.Skia` (PNG/SVG export on the server, `ChartExport`), `RioCharts.AI` (chart tools for AI agents), `RioCharts.Core` (the engine alone; RioCharts.Blazor already brings it).

## How it works

- `<RioChart>` holds series as child components (`<LineSeries>`, `<BarSeries>`, ...) and annotations (`<ReferenceLine>`, ...). Series render nothing themselves; the chart lays them out together.
- `Items` goes on the chart (shared by all series) or on each series. `TItem` is inferred from `Items`; set `TItem` on `<RioChart>` when only the series have `Items` or when the chart has event handlers (`OnPointClick`, ...).
- `XValue` returns the x value: `DateTime`/`DateTimeOffset` give a time axis, numbers a linear axis, strings a category axis (categories keep the order of the items). Times and numbers are sorted by the chart: no need to sort the items.
- Years as `int` (`XValue="e => e.Year"`) give a numeric axis: one bar per year, gaps for missing years, labels written as years (2024) with no format needed. For years as categories (no gaps, your own order such as newest first), return a string: `XValue="e => e.Year.ToString()"`.
- An `XValue` that returns `null` leaves the item out, on every kind of axis. To show missing values as a bar of their own, return a label: `XValue="e => e.Market ?? \"Unknown\""`.
- `YValue` returns `double?`; `null` leaves a gap. Cast `decimal` to `double`.
- Data over several powers of ten (1 to 1,000,000): a log y axis, `YAxis="@(new AxisOptions { Scale = ScaleType.Log })"` (`"scale": "log"` in JSON definitions). Values of zero or below are left out. The same on `XAxis` for numeric x under lines and scatter points (not bars), e.g. load time against page size, log on both axes.
- Many categories (e.g. bars per country): labels that do not fit slope at 45 degrees, so all show. `XAxis="@(new AxisOptions { LabelRotation = 90 })"` sets another angle; `LabelRotation = 0` keeps them horizontal and shows every n-th. Long names (e.g. clients on horizontal bars): `XAxis="@(new AxisOptions { LabelMaxWidth = 120 })"` shortens labels wider than 120 px with "…" (full name on hover). Larger or smaller text: `LabelFontSize` on an axis (tick labels and title) and `FontSize` on `LegendOptions`, in px (8 to 24, default 12); heavier text: `LabelFontWeight = FontWeight.SemiBold` (or `Bold`) on an axis, `FontWeight` on `LegendOptions`; the font comes from the page's CSS.
- Zebra stripes behind the plot: `YAxis="@(new AxisOptions { Stripes = true })"` fills every other gap between the ticks (on a category x axis, every other category), in a theme color that suits light and dark; `StripeColor = "#eef3fb"` picks a color and turns them on. Not ApexCharts' `grid.row.colors` arrays.
- Largest first: `Sort="ChartSort.Descending"` on a series orders by its values after `Aggregate` (e.g. counts): the categories of bar, line, area, box plot, dumbbell and heatmap charts, pie and donut slices, radial bars, radar spokes, funnel stages and bullets (ApexCharts `OrderBy`/`OrderByDescending`). By name or another key: order `Items`. Waterfalls ignore `Sort`. Sorting `Items` does not help with aggregates. Numeric and time x always run ascending; there is no reverse.
- One y axis per unit: `YAxes="@([new AxisOptions { Id = "kw", Title = "kW" }])"` on the chart and `YAxisId="kw"` on the series. Extra axes go right unless `Position = AxisPosition.Left`; several on one side sit side by side. Add `SeriesColor = true` to each axis to color it like its series.
- Few points on a line (say under 20): `Highlight="PointHighlight.All"` puts a dot on every point (`MarkerSize` for the diameter). Other values mark single points: `First`, `Last`, `Min`, `Max`, combined with `|`.
- Forecast, plan or target next to the actual values: `Dash="LineDash.Dashed"` or `Dash="LineDash.Dotted"` on a `LineSeries` (or the top line of an `AreaSeries`); the legend swatch shows the same pattern. JSON: `"dash": "dashed"`.
- Bars never take more than a fifth of the plot, so a lone bar after filtering stays narrow; `MaxBarWidth="40"` on a `BarSeries` caps them in pixels.
- `OnPointClick` on lines fires for a click within 16 px of a point (the closest point wins), so a click on the line next to a point picks it; between points far apart nothing is picked. Bars: anywhere on the bar.
- Pins: `OnPointClick` gives the item; add a `<PointAnnotation Id="..." X="item.Time" Y="item.Value" />` for it. With `OnAnnotationClick` set, a click on the pin raises `OnAnnotationClick` (with its `Id`), even on a data point: remove the pin there.
- Reference line style: `<ReferenceLine Value="200" Label="Target" Color="#dc2626" Dash="LineDash.Solid" StrokeWidth="2" />` (dashed, 1.25 px and muted by default; `LineDash.Dotted` too).
- Tooltip time: `XAxis="@(new AxisOptions { TooltipFormat = "d MMM HH:mm" })"` formats the tooltip header only (no seconds, no zone offset); `Format` is for the axis labels.
- Several items with the same x: `Aggregate="Aggregate.Sum"` (also Average, Min, Max, Count, Last), or `YAggregate="g => ..."` with your own calculation over the group.
- Error bars (bar, line and scatter series): `ErrorValue="m => m.StdDev"` (plus or minus, per item), `Error="2.5"` (the same for every point), or `ErrorLowValue` and `ErrorHighValue` (the ends, as values). JSON: `errorField`, `error`, `errorLow` and `errorHigh`.
- Time x per hour, day, month...: `Bucket="TimeBucket.Day"` on line, area and bar series gives one point per bucket, combined with `Aggregate` (average when not set). `TimeBucket.Auto` picks the bucket from the data's time span (about 50 points). With `TimeZone` on the chart, buckets follow that zone's calendar (a day is midnight to midnight there). No need to group in the query.
- Updates: selectors run once per data change. The chart reprocesses a series when `Items` is a new reference or `DataVersion` changes. Changing a list in place does nothing until you assign a new list or change `DataVersion`. For streaming data use a `SeriesBuffer`.
- Size: the chart fills its container's width; `Height` is 300 px by default.
- Number formats are .NET format strings (`Format="#,0 €"`, `"0.0 °C"`, `"0'%'"`) in the chart's `Culture` (default: the current culture). A series without `Format` uses its axis' `Format` in tooltips, data labels and the screen reader text, so setting it on the axis alone is enough; a series' `Format` never changes the axis. Ticks are never closer than the format can tell apart (`"#,0"` gives whole numbers).
- Labels a format string cannot write (bytes as KB/MB/GB, durations): `YAxis="@(new AxisOptions { LabelFormatter = v => ... })"`, a `Func<double, string>` that also writes the tooltips of series without a `Format`. Keep the values unscaled. For 1024-based units add `TickBase = 1024`, so ticks land on 20 MB, 40 MB rather than 47.7 MB.
- Settings shared by every chart (Culture, TimeZone, Height, Legend, Tooltip, XAxis, YAxis, Animation, Class): register them once in Program.cs, `builder.Services.AddRioCharts(new RioChartDefaults { Culture = ..., Height = 260 })` (optional; reaches every render mode). A cascaded `RioChartDefaults` (`<CascadingValue Value="sectionDefaults">`) overrides it for part of the app, or changes at runtime; `Defaults="compact"` on a chart passes a `RioChartDefaults` to that chart alone. Each setting: the chart's own parameter, else its `Defaults`, else the cascade, else the registered one. A chart's `YAxis` replaces the default axis as a whole (`defaults.YAxis with { Title = "kWh" }` keeps the rest).
- Colors: CSS colors or theme variables, e.g. `Color="#2563eb"` or `Color="--rio-negative"`. The palette and light/dark theme come from CSS variables (`--rio-series-1` ... `--rio-series-10`, `--rio-text`, ...); for your own palette (e.g. to match an ApexCharts palette), set them once in `app.css`: `:root { --rio-series-1: #008ffb; --rio-series-2: #00e396; }`. For one chart's colors from code (also in exports and JSON definitions), set `Palette` on the chart: `Palette="@(new[] { "#0b6e4f", "#c4721a" })"`; series, pie slices, funnel stages and treemap groups take the colors by position, repeating. A single-series bar chart uses `--rio-series-1` (or the first `Palette` color); `ColorValue` colors bars one by one. The dark theme follows the OS, or an ancestor with `data-theme="dark"`, Bootstrap's `data-bs-theme="dark"` or class `dark` (and `light` the same way), so an app's theme toggle works without extra code. A chart's `Theme` (`ChartTheme.Auto` default, `Light`, `Dark`; also in `RioChartDefaults`) wins over the page and the OS. Charts work with any component library; only dark mode may need a class. Tested in a Blazor Web App (details on the docs site's Component libraries page): BootstrapBlazor works as it is (it sets `data-bs-theme` on `<html>`). MudBlazor and Radzen need class `rio-theme-dark` or `rio-theme-light` on a wrapper in `MainLayout.razor` around the layout and the providers (`<div class="@(dark ? "rio-theme-dark" : "rio-theme-light")">`), from MudBlazor's `IsDarkMode`, or for Radzen `ThemeService.Theme` ending in `dark` (re-render on `ThemeChanged`). Ant Design Blazor draws modals at the end of `<body>`, so put the class on `<html>` with `JS.InvokeVoidAsync("document.documentElement.classList.toggle", "rio-theme-dark", dark)` (and `rio-theme-light` with `!dark`) where the app switches its stylesheet. Fluent UI Blazor (v5) sets `data-theme="dark"` itself; only its Light mode on a dark OS needs `rio-theme-light` on a wrapper around `FluentLayout` and `<FluentProviders />` while the mode is Light. Blazorise has no dark switch: set Bootstrap's `data-bs-theme` on `<html>` (`data-bs-theme="light"` in `App.razor` for a light-only app).
- Namespaces beyond the two usings: `RioCharts.Core.Data` (`SeriesData`, `SeriesBuffer`), `RioCharts.Core.Definitions` (`ChartDataset`, `ChartDefinitionJson`).

## Choosing a series

| To show | Component | Key parameters |
| --- | --- | --- |
| Change over time, trends | `LineSeries` | `XValue`, `YValue`, `Curve` |
| Volume over time, parts of a total over time | `AreaSeries` | `YAxis="@(new AxisOptions { Stacking = StackMode.Stacked })"` on the chart to stack |
| Compare categories | `BarSeries` | `Aggregate`, `Horizontal="true"` on the chart; stacked: `Stacking = StackMode.Stacked` on the y axis, `Stack` names for several stacks side by side |
| Shares per x value (100 % stacked) | `BarSeries`, `AreaSeries` | `YAxis="@(new AxisOptions { Stacking = StackMode.Percent })"` on the chart |
| Min to max band | `RangeAreaSeries` | `LowValue`, `YValue` |
| Relation between two numbers | `ScatterSeries` | `XValue` and `YValue` numeric, `TrendLine` |
| Three numbers per item (x, y and a size) | `ScatterSeries` with `SizeValue` | bubbles; `SizeName` labels the size in the tooltip |
| Shares of a whole | `PieSeries`, `DonutSeries` | `GroupSmallSlices` |
| Progress toward a goal | `RadialBarSeries` | `Max` |
| One value on a scale (load, how full), with ranges and a target | `GaugeSeries` | `Value` (or `YValue` per item, `XValue` its label), `Max`, `Target`, `ColorBands` |
| Values against targets in little space (KPIs) | `BulletSeries` | one per measure with `Value`, `Max`, `Target`; or Items with `XValue`, `YValue`, `TargetValue` |
| Stages narrowing down (visits → cart → purchase) | `FunnelSeries` | `XValue` (the stage), `YValue`; stages keep the items' order, each shows its share of the stage before; one funnel per chart |
| Several measures per item | `RadarSeries` | one series per item |
| A value per day over months or a year (orders, activity) | `CalendarSeries` | `XValue` a date or time; items on the same day add up (`Aggregate` to change), no `YValue` counts them; one calendar per chart |
| Values over two categories (hour × day) | `HeatmapSeries` | one series per row (`Name`); `XValue` the column, `YValue` the color; `Midpoint="0"` for changes (two colors); `ColorBands` for stepped colors (green/yellow/red ranges, with a legend of the bands) |
| Spread of values | `BoxPlotSeries` | raw values, or `Q1Value`, `MedianValue`, `Q3Value`; `Horizontal="true"` on the chart for rows |
| Distribution of values (e.g. response times) | `HistogramSeries` | one item per value, `XValue` the value; `BinWidth` or `BinCount` |
| Two values per category (before/after, plan/actual) | `DumbbellSeries` | `XValue` the category, `FromValue` the first value, `YValue` the second; `Horizontal="true"` on the chart for rows |
| Periods per row on a time axis (schedule, states over time) | `RangeBarSeries` | `RowValue`, `StartValue`, `EndValue`; one series per state |
| Open, high, low, close | `CandlestickSeries` | `OpenValue`, `HighValue`, `LowValue`, `CloseValue`, or raw values with `Bucket` |
| From a start value to an end value (result, budget) | `WaterfallSeries` | `YValue` the change, `IsTotal` marks totals; `Horizontal="true"` on the chart for rows |
| Hierarchy by size | `TreemapSeries` | `XValue` (path or name), `ParentValue`, `VisibleLevels` |
| Values per country, places on a world map | `MapSeries`, `MapBubbleSeries` | `MapSeries`: `XValue` the country code ("SE") or English name, `YValue` the value; `MapBubbleSeries`: `XValue` the place's name, `YValue` its size, `LatitudeValue`, `LongitudeValue`; `Projection="MapProjection.Mercator"` on the chart for the web-map look |

Check the parameters of each component in the reference below before using them.

## Examples

Each example is a complete component file. These exact files are compiled and rendered by the RioCharts tests.

{{examples}}

## Common mistakes

- No interactive render mode: the chart shows, but tooltips, zoom, clicks and downloads do nothing. Add `@rendermode InteractiveServer` (or WebAssembly/Auto) to the page.
- Changing a `List<T>` in place (`Add`, `Remove`) and expecting the chart to update: assign a new list, or change `DataVersion`.
- `YValue="x => x.Amount"` where `Amount` is `decimal`: write `(double)x.Amount`.
- Several series with their own `Items` and no `TItem` on `<RioChart>`: set `TItem="YourType"`.
- An event handler lambda (`OnPointClick="e => clicked = e"`) without `TItem`: Blazor cannot infer `TItem` through it and reports errors such as "Cannot convert lambda expression". Set `TItem="YourType"` on `<RioChart>`.
- Blazor-ApexCharts names: there is no `ApexPointSeries` or `SeriesType` parameter; each type is its own component (`<BarSeries>`, `<LineSeries>`, ...). `XValue`, `YValue`, `YAggregate` work as in ApexCharts.
- Animation options (ApexCharts `Animations`, Chart.js `animation`): `Animation="ChartAnimation.Entry"` (bars grow, lines draw on, pies turn in when a series appears: first render, a series added or shown again from the legend); the default `ChartAnimation.Fade` only fades the series in, `ChartAnimation.None` turns all motion off. Changed values, zoom and live data are never animated. There is no `Animate` parameter. Charts follow the browser's reduced-motion setting; `RespectReducedMotion="false"` (or in `RioChartDefaults`) ignores it, for internal apps where remote desktop or a group policy imposes it.
- Setting a width: not needed, the chart follows its container. Set `Height` for another height.
- Types not found (`SeriesData`, `SeriesBuffer`, `ChartDataset`): add `@using RioCharts.Core.Data` or `@using RioCharts.Core.Definitions`.
- Repeating `Culture`, `TimeZone`, `Height` or axis settings on every chart: register a `RioChartDefaults` with `AddRioCharts` instead (ApexCharts' `AddApexCharts` global options).
- Series without data, or all zeros, in the legend (ApexCharts `Legend.ShowForNullSeries`, `ShowForZeroSeries`): `HideEmptySeries="EmptySeries.NoData"` or `EmptySeries.NoDataOrZero` on `<RioChart>` leaves them out of the legend and the chart, and the other series keep their colors. Do not add or remove series components conditionally for this. JSON: `"hideEmptySeries": "noDataOrZero"`.
- Your own data label text (ApexCharts `DataLabels.Formatter`): `DataLabelFormat` on the series, with placeholders `{value}` (with `Format`), `{name}` (category, stage, slice, cell or date), `{series}`, `{share}` (pie, donut, treemap), `{ofPrevious}`/`{ofFirst}` (funnel), `{target}` (bullet): `DataLabelFormat="{value} users ({ofFirst})"`. `{{`/`}}` write a brace; an empty text hides a label. It does not turn labels on: bars and lines still need `DataLabels="true"`. JSON: `"dataLabelFormat"`. A text per item: `DataLabelValue="@(s => s.Late ? "{value} late" : null)"` (null keeps `DataLabelFormat`, empty hides; placeholders work, as `{{value}}` in an interpolated string; Blazor only).
- Pie percentages with decimals (ApexCharts `DataLabels.Formatter` on a pie): `PercentFormat="0.0%"` on `PieSeries`/`DonutSeries` (labels, tooltips, legend). `Format` formats the values, not the shares. JSON: `"percentFormat": "0.0%"`.
- Fake values to get stepped heatmap colors (ApexCharts `colorScale.ranges`): use `ColorBands` on the first `HeatmapSeries`.
- Pale chart text on a white page: the visitor's OS is dark and the app has no dark mode. Set `Theme = ChartTheme.Light` in `AddRioCharts` (or `class="rio-theme-light"` on `<html>`).
- Hard-coded colors for light and dark: use theme variables such as `--rio-negative` and `--rio-positive`; they follow the theme.

## Reference

Every public component and its parameters, from the XML docs. Types in `RioCharts.Core` and `RioCharts.Blazor` used by parameters follow the components.

{{api}}

## More

- Getting started: https://riocharts.com/getting-started
- All chart types with live examples: https://riocharts.com/gallery
- Chart definitions (JSON), explained with examples you can try: https://riocharts.com/definitions
- AI agents and MCP (`riocharts-mcp` renders charts to PNG and turns definitions into Razor): https://riocharts.com/ai
- Source: https://github.com/joadan/RioCharts
