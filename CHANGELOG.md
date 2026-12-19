# Changelog

All notable changes are listed here. From 1.0, updates within 1.x never break code that uses
the public API or saved chart definitions; breaking changes from earlier previews are called out under **Breaking**.

## Unreleased

### Added

- `RespectReducedMotion` on `RioChart` and `RioChartDefaults` (default true). False makes a chart move as `Animation`
  says even when the browser asks for reduced motion. Windows asks for it when animation effects are off, which remote
  desktop, Citrix and other virtual desktop sessions and many group policies do, and users there often can't change
  it. Meant for internal apps; leave it on for a public site.
- `DataLabelFormat` on every series (`dataLabelFormat` in JSON definitions): your own data label text, with
  placeholders the chart fills in: `{value}` (with `Format`), `{name}` (category, stage, slice, cell or date), `{series}`,
  and where the chart type has them `{share}` (pie, donut, treemap), `{ofPrevious}` and `{ofFirst}` (funnel) and
  `{target}` (bullet). For example `"{value} ({ofFirst})"` shows a funnel stage's share of the first stage instead of the
  one before, and `"{name}: {share}"` names pie slices. `{{` and `}}` write a brace, an empty text hides a label, and a
  placeholder the chart type doesn't have is written as is, with a warning. Without it, labels are as before.
- `DataLabelValue` on every series component: a data label text per item, e.g.
  `s => s.Users >= s.Goal ? "{value} ✓" : null`. Null keeps `DataLabelFormat` (or the chart's own text), an empty text
  hides that label, and the text may use the same placeholders. Aggregated points take their first item's text. Runs
  once per data change; Blazor only (not in JSON definitions, not with `Data` or a `SeriesBuffer`).

### Changed

- Funnel stages are now all the same height, and the last stage narrows at the slope of the one above (to at most half
  its width) instead of ending in a rectangle. Before, small stages were too tall (a stage a quarter as wide as the
  first could be half as tall) and the sides bent at a different angle at every stage. Only the width shows a stage's
  value now, and equal drops make a straight side.

## 1.0.181 (2026-12-10)

### Fixed

- On touch screens the tooltip disappeared as soon as the finger lifted (most of the time). It now stays until the next
  tap moves it, or a tap on an empty spot or outside the chart, or a scroll, closes it (#140).
- An interactive chart that isn't prerendered no longer appears squeezed and then jumps to its width: it was first drawn
  at 640 px and scaled into its box until the browser had measured it, which looked like an animation even with
  `ChartAnimation.None`. It now draws nothing (keeping its height) until it is measured, then draws once. Prerendered
  charts and charts with a fixed `Width` draw at once, as before (#139).

## 1.0.175 (2026-12-09)

### Added

- `LabelFontSize` on `AxisOptions` (`labelFontSize` in JSON definitions): the size of an axis' tick labels and title,
  in pixels (8 to 24). Each axis has its own, and the layout measures the labels at that size, so margins, rotation and
  the label row follow. On columns, lines, areas, scatter, horizontal bars, range bars and heatmaps (#130).
- `FontSize` on `LegendOptions` (`"legend": { "fontSize": 11 }`): the legend's text size, on every chart type, also the
  color scale of heatmaps, calendars and maps and the bubble size legend (#130).
- `Font` on `ChartDefinition` (`"font": "serif"` in JSON definitions: `sansSerif`, `serif` or `monospace`): the kind of
  font for server-side export and riocharts-mcp, turned into a list of fonts common on Windows, macOS and Linux. In a page
  the chart keeps using the page's font, set with CSS (#130).
- `LabelFontWeight` on `AxisOptions` and `FontWeight` on `LegendOptions` (`"labelFontWeight": "bold"`,
  `"legend": { "fontWeight": "semiBold" }`): heavier axis labels and legend text, with the new `FontWeight` enum
  (`Normal`, `Medium`, `SemiBold`, `Bold`; the values are the CSS weights). An axis title is at least as heavy as its
  labels, and the layout measures heavier text wider (#130).
- `Dash` and `StrokeWidth` on `ReferenceLine` (`"dash": "solid"`, `"strokeWidth": 2` on an annotation in JSON
  definitions): a solid, dashed (the default) or dotted reference line, 0.5 to 8 px wide (default 1.25) (#134).

### Fixed

- `Color` on reference lines and bands did nothing on horizontal bar and range bar charts: the line, band and label
  now take it, as on other charts (#134).
- `ChartRazor` (get_razor) left out the `Color` of annotations.

## 1.0.167 (2026-12-08)

### Added

- `LabelMaxWidth` on `AxisOptions` (`labelMaxWidth` in JSON definitions): the widest a category label may be, in pixels.
  Longer labels are shortened with "…". It goes on the axis with the categories: x for columns and horizontal bars, y for
  range bars and heatmap rows. Without it, horizontal bar rows keep their limit of 45 % of the chart's width. Like
  ApexCharts' `MaxWidth` on axis labels (#126).
- A category label shortened with "…" shows its full text on hover (an SVG `<title>`), on every axis and in bullet charts.
- `Palette` on `RioChart` and `ChartDefinition` (`"palette"` in JSON definitions): the chart's own colors in order, CSS
  colors or theme variables. Series, pie and donut slices, funnel stages and treemap groups take them by position,
  repeating. Unlike the `--rio-series-*` CSS variables, it also works in server-side export (#121).
- `StackMode.Stacked` on an axis (`"y": { "stacking": "stacked" }` in JSON definitions) stacks its line, area and bar series
  without `Stack` names, the way `StackMode.Percent` already did. `Stack` names are now only needed for several stacks side
  by side. `StackMode.None` is the default (#127).

### Deprecated

- `StackMode.Normal`: use `StackMode.None`, the same value, or `StackMode.Stacked`. Until 2.0, series that share a `Stack`
  name still stack on an axis without stacking, so existing charts look the same.

### Changed

- `"stacking": "stacked"` (and `"absolute"`) in a JSON definition now means `StackMode.Stacked`, so series without a
  `stack` name stack too. Before, the words meant the default, and only named series stacked.

## 1.0.159 (2026-12-07)

### Added

- `HideEmptySeries` on `<RioChart>` (`hideEmptySeries` in JSON definitions) leaves out series with nothing to show:
  `EmptySeries.NoData` those without values, `EmptySeries.NoDataOrZero` also those whose values are all 0. A left-out
  series has no legend item, draws nothing, has no tooltip row and takes no bar slot; the other series keep their colors.
  The default, `EmptySeries.None`, keeps every series as before. Like ApexCharts' `ShowForNullSeries` and
  `ShowForZeroSeries` (#119).
- `Sort` on every series with categories, not only `LineSeries`, `AreaSeries` and `BarSeries`: `PieSeries` and `DonutSeries`
  (slices), `RadialBarSeries`, `RadarSeries` (spokes), `FunnelSeries` (stages), `BulletSeries`, `BoxPlotSeries` (by
  median), `DumbbellSeries`, `HeatmapSeries` (columns) and `RangeAreaSeries`. `ChartSort.Descending` puts the largest
  first, after `Aggregate`; ties keep the order of the items. Like ApexCharts' `OrderBy` and `OrderByDescending` by
  value; for any other order, order the items (#121).
- `PercentFormat` on `PieSeries` and `DonutSeries` (`percentFormat` in JSON definitions) writes slice shares with a .NET
  percent format, e.g. `"0.0%"` for one decimal, in labels, tooltips, legend summaries and screen reader text. The default
  stays whole percents (#121).

### Changed

- A waterfall ignores `sort` and warns: its steps follow each other. Before, `"sort"` in a JSON definition reordered
  a waterfall's steps, so its running total no longer matched the data.
- Razor written from a definition (`ChartRazor`, `get_razor`) sets `Sort="ChartSort..."` on every series that takes it
  (pies, funnels, radar and the others above) instead of a note to sort in the query.

### Fixed

- Hovering a `RangeAreaSeries` marks both ends of the band, its low and its high value. Before, only the high got a
  dot, though the tooltip showed both.
- Whole-number years as x (an `int Year` in `XValue`) are written as years, 2024, on the axis, in tooltips and in
  screen reader text, in every culture. Before, the axis showed 2.019k, 2.02k (2,019k in cultures with a decimal
  comma). Applies when the x axis has no `Format` and every x value is a whole number from 1800 to 2200.
- Compact tick labels (1.2k, 3.4M) are used only while they need at most two decimals; closer ticks get the next
  smaller unit or the plain number (1,001, 1,002 rather than 1.001k, 1.002k).
- A series with `Aggregate.Count` gets whole-number ticks on its value axis (0, 1, 2, not 0, 0.5, 1).
- An `XValue` that returns `null` for a category now leaves the item out, as it already did with `Aggregate` or
  `YAggregate` and for numbers and times. Before, a series without an aggregate drew an extra category with an empty
  label. To keep such items, return a label (`e.Market ?? "Unknown"`).

### Docs

- Coming from Blazor-ApexCharts and the guide for coding agents: years on the x axis, what a null x does, why
  numeric and time axes always run ascending (pass years as strings for newest first), matching an ApexCharts palette
  with `--rio-series-N` in `app.css`, and the `using RioCharts.Blazor;` that `AddRioCharts(new RioChartDefaults ...)`
  needs in `Program.cs` (also in the README's snippet for coding agents and in `llms.txt`).

## 1.0.146 (2026-12-07)

The first stable release. The API and the JSON definition format are now stable: 1.x only adds, never breaks (see
[versions and support](https://riocharts.com/versions)). The packages are no longer prereleases: install them
without `--prerelease`.

### Added

- Docs site: search. The header's search box (Ctrl+K or "/") finds pages, sections and examples, the Gallery's
  chart names, and every component and parameter used in an example, linked to the example that shows it (`Curve` →
  Lines and areas › Curves). It all runs in the browser.
- Docs site: an "On this page" list next to pages with three or more sections, marking the one in view. It is part
  of the prerendered HTML.
- Docs site: a reference page, "Components and parameters" (`riocharts.com/reference`), listing every component,
  parameter and type with its type, default, enum values and docs. Each parameter links to up to three live examples
  that use it, and every entry can be linked to (`reference#lineseries-curve`). It is made from the code and its XML
  docs, like `llms-full.txt`, so it matches the version the site runs. Search now finds all of it, including
  parameters no example uses yet and the properties of options types such as `AxisOptions.Stripes`.
- Docs site: the Gallery filters its charts by what they are for (over time, compare, part of a whole, distribution,
  single values, maps). Its "What each chart type supports" table has two more columns, Annotations and Horizontal, and
  links each type to its page.
- Docs site: the table is checked. `ChartFeaturesTests` lays out every reference chart with and without each feature
  (data labels, zoom, annotations, horizontal) and fails when a cell says otherwise, or when a chart type has no row.
- Docs site: the sidebar's Features group is split into Data and axes, Interaction, and Look and output.
- Docs site: examples for the options that had none: times without a zone (`UnspecifiedTimes`) and grid lines
  (`GridLines`) on Axes and time; `OnAnnotationChanged`, `LabelPosition` and `ExpandsDomain` (with `Layer` and `YAxisId`)
  on Annotations; `OnLegendClick` and `Class` are explained where they belong.
- Docs site: the reference page links a parameter to more of the examples that show it: also when it is set with
  `@bind-` (which counts for its `Changed` callback too), given as a child tag (`<TooltipTemplate>`), or named in the
  text of a page that shows the component.

### Fixed

- The dot on a hovered point follows the series' `MarkerSize` on lines and areas, with or without `Highlight` dots
  (#114). It was always the default size. On scatter series it follows it too, but is never smaller than the default,
  so the hovered point stands out among small markers.

## 1.0.132-rc (2026-12-06)

Seventh release candidate for 1.0: two additions asked for in issues, nothing breaking. New API: `Defaults` on
`RioChart`, `Stripes` and `StripeColor` on `AxisOptions`, `ThemeTokens.Stripe`.

### Added

- Blazor: a `Defaults` parameter on `RioChart` takes a `RioChartDefaults` for that chart alone, e.g.
  `<RioChart Defaults="compact">`, instead of wrapping it in a `<CascadingValue>`. Each setting comes from the chart's
  own parameter, else `Defaults`, else a cascaded `RioChartDefaults`, else the ones registered with `AddRioCharts`
  (#101).
- Zebra stripes: `Stripes = true` on an axis (`AxisOptions`) fills every other gap between its ticks, or every other
  category on a category axis, in the theme's new `--rio-stripe` color (light and dark, also in server export).
  `StripeColor` sets another color and turns them on by itself. The stripes follow the tick values, so they stay put
  when the chart zooms or scrolls. Works on line, area, bar, horizontal bar and range bar charts, and in JSON
  definitions (`"y": { "stripes": true }`) (#102).
- Docs site: every section heading can be linked to, e.g. `riocharts.com/theming#tokens`: headings get an id and a
  "#" link on hover, like the examples, and land below the sticky header.
- Docs site: stylesheet links carry the file's hash (`?v=`), so right after a release the new site no longer runs
  with stylesheets the browser cached from the old one (new zebra stripes showed black for up to 10 minutes).

## 1.0.121-rc (2026-12-06)

Sixth release candidate for 1.0: entry animations. One breaking change, the only one during the freeze: `Animate`
becomes `Animation`, a `ChartAnimation` (`None`, `Fade`, `Entry`). New API: `ChartAnimation`, `Animation` on
`RioChart` and `RioChartDefaults`.

### Breaking

- Blazor: `Animate` on `RioChart` and `RioChartDefaults` is replaced by `Animation`, a `ChartAnimation`: `Fade`
  (default, the fades as before) or `None` (nothing moves). `Animate="true"` read as if charts animated, when it only
  switched the fades, and the levels leave room for opt-in animations later. Replace `Animate="false"` with
  `Animation="ChartAnimation.None"`, and `new RioChartDefaults { Animate = false }` with
  `new RioChartDefaults { Animation = ChartAnimation.None }`. This is the one breaking change during the 1.0 freeze.

### Added

- Blazor: entry animations, opt-in with `Animation="ChartAnimation.Entry"` (or in `RioChartDefaults`): when a series
  appears (the chart is first drawn, a series is added or shown again from the legend), bars and columns grow from the zero line, lines, areas and points are drawn from left to right
  (also on the canvas layer), pies and radial bars turn in and radar shapes grow out from the center; other chart
  types fade, and data labels appear once the shapes are nearly in place. Changed values, zoom and streaming are still
  drawn at once. With reduced motion the series only fade in. A prerendered chart stands still until it is
  interactive, so the animation plays once. `--rio-animation-duration` sets the length (default `0.7s`).
- Docs site: an Animations page (Features, after Theming) with every chart type moving in, the levels, what each
  chart does, reduced motion (and why Windows under Citrix or remote desktop may report it), length and prerendering.
  Theming's Motion section points to it.

## 1.0.111-rc (2026-12-05)

Fifth release candidate for 1.0: a `Theme` setting for apps without a dark mode, and a console warning when the
chart's styles aren't linked. No breaking changes; new API: `ChartTheme`, `Theme` on `RioChart` and
`RioChartDefaults`.

- Blazor: a `Theme` setting on `RioChart` and `RioChartDefaults`: `ChartTheme.Auto` (default, follows the page's
  theme, else the OS, as before), `Light` or `Dark`. An app without a dark mode sets
  `AddRioCharts(new RioChartDefaults { Theme = ChartTheme.Light })` once instead of a class on `<html>`; an app with
  its own switch can pass `Theme="@(dark ? ChartTheme.Dark : ChartTheme.Light)"`. A chart's `Theme` wins over the
  page's theme and the OS. The `rio-theme-light`/`rio-theme-dark` classes keep working.
- Blazor: when the app doesn't link its scoped CSS bundle (`{App}.styles.css`), the chart's JS module logs one
  console warning naming the missing link. Without it the chart drew with broken tooltips (a black box below the
  chart), no default series colors, no animations and the browser's focus outline, and nothing said why (#93).
  Getting Started and the guide for coding agents describe the symptoms and the fix.
- Docs site: the From AI agents card on the front page names the `RioCharts.AI` package, like the other cards name
  the package you add to your app; `riocharts-mcp` stays in its text.
- Docs: a Component libraries page (Start group) for the six most-starred Blazor component libraries: MudBlazor,
  Ant Design Blazor, BootstrapBlazor, Fluent UI Blazor, Radzen and Blazorise. Charts work in their cards, tabs, panels
  and dialogs; most switch dark mode in a way charts can't see, so they kept following the OS (pale text in a light
  app on a dark OS). The page shows what each needs: class `rio-theme-dark`/`rio-theme-light` on a wrapper
  (MudBlazor, Radzen; Fluent UI only in Light mode) or on `<html>` (Ant Design, whose modals sit at the end of
  `<body>`), Bootstrap's `data-bs-theme` (Blazorise), or nothing (BootstrapBlazor). The guide for coding agents says
  the same, and Theming links to the page. The page says charts work with any component library (these six are the
  ones tested). A For library maintainers section recommends putting the theme on `<html>` with `data-theme`,
  `data-bs-theme` or class `dark`, saying `light` rather than leaving it out, and keeping it in step; it invites
  maintainers to open an issue to be added.
- Docs: apps without a dark mode, such as the Blazor templates, should say so. Charts follow the OS setting, so on a
  dark OS they turned dark, with pale text, on the app's white page (checked in a `dotnet new blazor` app). Getting
  started, Theming, the guide for coding agents and the agent snippets in the READMEs now recommend
  `Theme = ChartTheme.Light` in `AddRioCharts` (above); `class="rio-theme-light"` on `<html>` does the same in CSS.
  The Demo and RenderModes samples, which have no dark mode, use the class.

## 1.0.86-rc (2026-11-30)

Fourth release candidate for 1.0: a fix for charts that froze the page when a series got a new `Items` list on every
render (#81). No breaking changes and no new API.

- Fix: a series with a new `Items` list on every render, such as `Items="GetOrders()"` in markup, made the chart lay
  out for ever and freeze the page, without an error (#81). The chart no longer runs its series markup on its own
  renders (layout, resize, legend toggles), only when the page renders it; a new list then reprocesses the series once.
- Guide for coding agents (`llms-full.txt`, `get_usage`): the "All chart types with live examples" link goes to the
  gallery instead of the Lines and areas page. So does Examples in the docs site header.

## 1.0.77-rc (2026-11-27)

Third release candidate for 1.0: dashed and dotted lines (contributed in #75), and `ChartDefinitionJson.Serialize`
writes non-ASCII text as it is. No breaking changes; the new API is
`LineDash`, `SeriesOptions.Dash` and `Dash` on `LineSeries` and `AreaSeries`, and `"dash"` in JSON definitions.

- Dashed and dotted lines: `Dash="LineDash.Dashed"` or `LineDash.Dotted` on `LineSeries` and `AreaSeries` (the area's
  top line; the fill stays), for a forecast, plan or target next to the actual values. The pattern scales with
  `StrokeWidth`, the legend swatch shows it too, and SVG, canvas and PNG export draw it the same. JSON definitions:
  `"dash": "dashed"` (also `"dotted"`, `"solid"`); `ChartRazor` writes `Dash`.
- Docs site: the editor starts from the data. Pick the dataset and tap the fields to show; up to four charts that fit
  them appear as cards, drawn small with the data, with the rest listed under Also. A text field alone counts the rows
  (orders per channel). The charts by goal moved under All charts. Each tap on a field switches to the best fitting
  chart at once; when the fields make no chart, the chart is hidden until they do. Several numbers make one series
  each on a line, area, columns or bars (sessions and revenue by hour). A picked number's chip has its aggregate as a small
  menu (sessions Sum, responseMs Average), kept per value when the chart changes.
- Docs site: the tables on Large data and Server export scroll on their own on a phone, instead of making the whole
  page scroll sideways.
- Docs site: in the editor, picking what to show (Compare, Parts of a whole...) switches the chart at once, to the
  chart you last used there or else the first one. Going back brings that chart and its fields back as they were.
  Horizontal bars over time group the rows per day, month... like Bars, instead of drawing a bar for every row.
- Docs site: the editor only offers the charts the data can draw. The others are greyed, with what they would need
  ("Scatter needs another number field", "Countries needs a field with country names or codes"), and a goal none of
  whose charts fit is greyed too. Picking a goal starts on a chart that fits. A funnel sorts its stages largest first
  (Sort and filter to change it), so it narrows whatever the order of the rows; charts without a Sort section, such as
  a line, drop the sort.
- Docs site: the home page has the menu button on small screens too. Before, phones saw no way to the docs from
  the home page, since the header links are hidden there.
- `ChartDefinitionJson.Serialize` writes text as it is (`"#,0 €"`, `"°C"`) instead of escaping every non-ASCII
  character as a `\u…` sequence. Characters
  that matter in HTML (`<`, `>`, `&`, quotes) are still escaped. Saved definitions read the same either way.
- Docs site: Chart definitions is now a reference to read: one idea per section (data, chart types, shaping the data,
  axes, errors, versions), each definition next to the chart it draws, and a slim Try it at the end. The chart editor
  moved to the dashboards page ("Try the editor" in the header), marked as under development, together with Use your
  own data.
- Docs site: the editor works like a chart builder. Pick what to show (change over time, compare, parts
  of a whole...) and a chart. Then fill in the data it needs, in its own words (Categories, Bar height: Sum of
  revenue), and fine-tune in a few folded sections that say what is set. The full option list stays under All options.
- Docs site: the playground has a property panel next to the JSON. It lists every option with its description,
  searchable, with pickers for the dataset's fields; the panel and the JSON stay in sync. **Your data** charts a CSV or
  JSON file of your own, read in the browser and never sent anywhere (usage statistics stop when you open it). No
  library changes.
- Docs site: a page on dashboards your users configure (https://riocharts.com/dashboards). It covers saving a definition
  per user and tile, giving each user their data with `IChartDataSource`, ways to let users edit, and why it is safe to
  store what users write, with a live dashboard whose tiles you can edit, add and remove.

## 1.0.42-rc (2026-11-25)

Second release candidate for 1.0: fixes from a review of the whole library. No breaking changes; the only new API is
two chart texts, `ChartTexts.LegendHidden` and `ChartTexts.LegendNoData`.

### Fixed

- `SeriesBuffer` with a `TimeWindow` kept every point after one arrived out of order (a late sample): it now keeps
  trimming to the window, measured from the last point appended.
- A chart disposed while its JS module was still loading (navigating away right after the page opened) started the
  module anyway and left its observers, listeners and .NET callback object behind. It now releases them, and a JS
  error during dispose no longer skips the cleanup.
- Time strings with an offset but no `T` (`"2026-03-01 12:00+02:00"`) or with an hours-only offset (`"…T12:00-05"`) in
  annotations and ranges were read in the server's time zone when a chart `TimeZone` was set. They are now instants.
- `ExportCsv` wrote the repeated hour of a daylight saving change (02:30+02:00 and 02:30+01:00) as one row with the
  first offset. Each offset now gets its own row, in time order.
- `ExportCsv` puts an apostrophe in front of a header or category that starts with `=`, `+`, `-` or `@` (and is not a
  number), so a spreadsheet opening the file never runs it as a formula.
- Compact tooltip and data label values that round up to the next unit use it: 999,960,000 is "1B", not "1,000M".
- SVG export with `CssVariables` escapes the theme colors in `var(…)` fallbacks, like everywhere else.
- `BoxSummary.FromFiveNumbers` sorts the given numbers when one of them is missing (NaN), and `Min`/`Max` include the
  outliers in that case too.
- A callout whose label is wider than the plot threw; its label is now shortened with "…" to fit.
- A bullet with a fixed `Min`/`Max` and no nice tick between them (5.1 to 9.3 in a narrow chart) threw; it now labels
  both ends.
- A JSON definition with `"field": null` (a filter, a treemap path) threw while binding; it is now a definition error.
- A y `Min` above every value (or a `Max` below every value) collapsed the axis to nothing; the axis now starts at the
  fixed end and goes the other way. The same for x. Equal `Min` and `Max` give one step.
- Horizontal bars and heatmap cells outside a fixed value or x range are cut at the plot instead of drawn over the
  labels and past the chart.
- A funnel with more stages than fit (30 in a 300 px chart) ran off the bottom; the stages now share the height, without
  the name column when the names do not fit (tooltips and the description still name them).
- A radar with `Y.Min` equal to `Y.Max` (or above it) drew its grid at the corner; it now warns and uses the automatic
  range.
- The screen reader description gives times in the chart's `TimeZone` (it gave UTC) and numeric x values in the x
  axis format (it gave e.g. "1.235E+04").
- A calendar with a `timeBucket` other than day drew wrong cells; it always buckets by day now and warns when another
  bucket was asked for.
- Legend items are announced as hidden or without data in the chart's language (new `ChartTexts.LegendHidden` and
  `LegendNoData`), not always in English.
- The legend tooltip of a hidden treemap group showed 0; it shows the group's total.
- In stacked lines and areas, a gap in a lower series made the series above it drop to its own value there; they now
  have a gap at that x too. Stacked bars are unchanged (a missing value is an empty segment).
- A pie or radial bar with equal start and end angles drew nothing; it now warns and uses a full circle (pie) or
  270° (radial bar).
- "Other" in a pie never takes every slice, and with Other hidden its tooltip shares are of the whole pie (it showed
  "∞%" or shares of the rest).
- A radial bar running counter-clockwise (`EndAngle` below `StartAngle`) can be hovered over its whole track, as a
  clockwise one can.
- The description of a waterfall gives its running total (range and where it ends), not the changes.
- Thinning a range area with many points kept the band filled across a missing low value; the gap stays.
- A scatter trend line on a log axis was drawn as one straight segment; it now follows the fitted line, with a gap
  where the fit is zero or below on a log y axis.

## 1.0.2-rc (2026-11-25)

Release candidate for 1.0. Everything below is in it.

### Upgrading from 0.7.6-preview

Most apps only need the first two renames. Search and replace, then build:

| Before | After |
| --- | --- |
| `SelectionMode.Points`, `SelectionMode.Range` | `ChartSelectionMode.Points`, `ChartSelectionMode.Range` |
| `<MapBubbleSeries Latitude="..." Longitude="...">` | `LatitudeValue="..."`, `LongitudeValue="..."` |
| `using RioCharts.Core.Scene;` for `ThemeTokens` | `using RioCharts.Core;` |
| `ChartLayout.OtherSliceKey` | `SeriesOptions.OtherSliceKey` |
| `ChartExport.ToPng(chart.Layout.Scene)` (a Blazor chart on the server) | `chart.ExportPngAsync()` in the browser, or `ChartExport.ToPng(definition, data)` |
| `ChartExport.Layout`, `ChartExport.ToSvg/ToPng(Scene)`, `SkiaRenderer`, `SvgExporter` | `ChartExport.ToSvg`, `ToPng` or `WritePngAsync` with a definition and data |
| `ChartLayout.Compute`, `Scene` and its nodes, `LayoutOptions`, text measurers | Internal: draw with a component, or export with RioCharts.Skia |
| Scales, formatters, `Lttb`, `Bins`, `TimeBuckets`, `EqualEarth`, `Mercator` | Internal: the components and definitions do this for you |
| `SeriesData.FromTimeBuckets`, `FromCandleBuckets`, `FromBins`, `SeriesData.Box`, `Candles` | Internal: use `Bucket`, `BinWidth` and the series components, or `WithBox`/`WithCandles` |

Behavior that changes without a compile error: `ChartDefinitionJson.Serialize` writes `"version": 1`; zoom and range
selection stay off on funnels and bullets; the screen reader text of dumbbells and bubble maps is fuller. From 1.0 on,
what is kept and what may change is on [Versions and support](https://riocharts.com/versions).

### Changes

- Fixed: in Windows High Contrast (forced colors), a chart with `SeriesLayer.Canvas` drew every series in the text color,
  the tooltip's color dots disappeared, and `ExportPngAsync` could fill the background with the text color. Data colors
  now stay as they are; the rest of the chart takes the system colors.
- Screen reader text: a map with only bubbles now lists its places and values, largest first (it said just "Map."), and
  a map with countries and bubbles lists both. A dumbbell chart now reads both ends of each dumbbell
  ("Utrecht 33% to 41%, ...") instead of only the second values. The `<desc>` of these charts changes.
- Fixed: `Zoomable` and `Selection="ChartSelectionMode.Range"` on a funnel or bullet chart turned on drag-zoom and range
  selection that did nothing; they now stay off there.
- Fixed: the warning for a candlestick without candles named `SeriesData.FromCandleBuckets`, which is internal now.
- Docs: "What each chart type supports" on the Gallery page: legend, data labels, highlight, zoom, live data and canvas
  per chart type.
- JSON definitions have a format version: `"version": 1` (`ChartDefinition.Version`, `ChartDefinitionJson.FormatVersion`).
  It is optional (missing means 1); `ChartDefinitionJson.Serialize` now writes it. Every 1.x will read version 1
  definitions: fields, chart type names and synonyms may be added, never removed. A newer or unreadable version is read
  with a warning. Docs: "Saved definitions keep working" on the Definitions page.
- **Breaking:** `MapBubbleSeries.Latitude` and `Longitude` are now `LatitudeValue` and `LongitudeValue`
  (`LatitudeValue="c => c.Latitude"`), like every other item function (`XValue`, `SizeValue`, ...). JSON definitions keep
  `latitude` and `longitude`.
- **Breaking:** the selection enum `SelectionMode` is now `ChartSelectionMode` (`Selection="ChartSelectionMode.Points"`),
  since MudBlazor has a `SelectionMode` too and apps importing both namespaces failed to compile (CS0104).
- **Breaking:** the scene and layout engine are internal, the first step of the 1.0 plan (`docs/v1.md`): the
  `RioCharts.Core.Scene` and `RioCharts.Core.Layout` types (`ChartLayout`, `ChartLayoutResult`, `LayoutOptions`,
  `Scene`, nodes, styles, hit-test and tooltip models), `LineGenerator`, the text measurers, and in RioCharts.Skia
  `SkiaRenderer`, `SvgExporter`, `SkiaFonts`, `SkiaTextMeasurer`, `ChartExport.Layout` and `ChartExport.ToSvg/ToPng(Scene)`.
  Export with `ChartExport.ToPng`/`ToSvg`/`WritePngAsync` from a definition and data. Also:
  - `ThemeTokens` moved from `RioCharts.Core.Scene` to `RioCharts.Core`.
  - The pie "Other" slice id is `SeriesOptions.OtherSliceKey` (was `ChartLayout.OtherSliceKey`).
  - `RioChart.Layout` is internal: export a component chart with `ExportPngAsync`/`ExportSvgAsync`, or save its
    `GetDefinition()`.
- **Breaking:** more engine helpers are internal (1.0 API review): the scales (`ContinuousScale`, `BandScale`, `IScale`,
  `NiceTicks`, `TimeTicks`, `TimeInterval`, `TimeUnit`), the formatters (`NumberFormatter`, `TimeFormatter`,
  `ValueFormatter`), the map projections (`EqualEarth`, `Mercator`; pick one with `MapProjection`), and the data helpers
  `Lttb`, `Bins`, `TimeBuckets`, `Aggregation`, `AxisValue`, `ChartCsv`, `TimeConversion`, `BoxColumns` and `CandleColumns`, with
  `SeriesData.Box`, `SeriesData.Candles`, `SeriesData.FromTimeBuckets`, `FromCandleBuckets` and `FromBins`. The chart
  components still group, bin and downsample as before. `riocharts-mcp`'s `LocalServer` and `ServerOptions` are internal
  too. Still public: `SeriesData.WithBox`/`WithCandles` with `BoxSummary`/`CandleSummary`, `SeriesBuffer.ConsumeAsync`
  and the `WorldMap` country lookup.
- Color scale legends follow `Legend.Position`: with `LegendPosition.Bottom` (also from `RioChartDefaults`) the scale of
  a heatmap, calendar heatmap or map, and a heatmap's color bands, sit below the chart instead of above it. `Right`
  keeps them above (a scale is a wide strip).
- `AxisOptions.TickBase` (`"tickBase"` in JSON): tick steps in units of a power of this base, e.g. 1024 for bytes, so
  with a 1024-based `LabelFormatter` the ticks read 20 MB, 40 MB instead of 47.7 MB, 95.4 MB. Docs: the bytes example
  on the Axes page now uses it.
- Docs site: a visit is one Clarity session again. Clarity runs without cookies, and it restarted (as a new visitor)
  on every page change; it now records the whole visit and tags each page opened (`page`).

## 0.7.6-preview (2026-11-24)

- Fixed: charts with an axis `Format` (e.g. `"#,0"`) or a log axis crashed with a `FormatException` when the current
  culture writes the minus sign as U+2212 (sv-SE, nb-NO, fi-FI and others). The power of ten for the tick step was
  written in the current culture and parsed back in the invariant one. A new test renders every reference chart with
  the current culture set to sv-SE and checks it against its snapshot.
- A chart whose layout fails no longer takes the page down: it logs the exception through the app's `ILogger` and
  shows its empty state with "The chart could not be drawn" (`ChartTexts.ChartFailed`, in all built-in languages).
- `ColorBand.Label` (`"label"` in JSON) names a band, e.g. "High"; a heatmap's legend shows it instead of the range.
- `llms-full.txt` now lists `RioChartDefaults` and its settings.

## 0.7.2-preview (2026-11-24)

- Heatmaps with stepped colors: `ColorBands` on the first `HeatmapSeries` (`"colorBands"` in JSON) gives each cell the
  solid color of the band its value is in (e.g. green, yellow and red ranges), and the legend lists the bands
  ("< 50", "50–80", "> 80"). `ColorValue` (`"colorField"`) now also works on heatmaps: a cell's own solid color, which
  wins over the scale and the bands. Data labels on light colors are dark. Docs: a "Stepped colors" example.
- Shared chart defaults: cascade a `RioChartDefaults` (Culture, TimeZone, UnspecifiedTimes, Height, Legend, Tooltip,
  XAxis, YAxis, Animate, KeyboardNavigation, Class) once, e.g. around the router, instead of repeating them on every
  chart. A parameter set on the chart wins. Docs: a "Shared defaults" example on Getting started.
- `builder.Services.AddRioCharts(new RioChartDefaults { ... })` registers app-wide chart defaults (optional; charts still
  need no registration). Unlike a cascade it reaches every render mode. Each setting comes from the chart, else a
  cascaded `RioChartDefaults`, else the registered one, else the built-in default. Replaces ApexCharts' `AddApexCharts`
  global options; listed on "Coming from ApexCharts".
- Axis label functions: `AxisOptions.LabelFormatter` (`Func<double, string>`) writes the labels of a numeric axis when
  a format string is not enough, e.g. bytes as KB, MB or GB. Series on the axis without a `Format` of their own use it
  for tooltips, data labels and the screen reader text too. Not part of JSON definitions. Docs: "Labels from a function"
  on the Axes page.
- Ticks follow the axis format's precision: they are never closer than the format can tell apart, so a maximum of 2
  with `Format = "#,0"` gives 0, 1, 2 instead of `0 1 1 2 2`, and `"P0"` keeps whole percents. When every value is 0,
  the axis now runs from 0 to 1 instead of −1 to 1. A behavior change for charts with these formats or data.
- Screen reader summaries write values with the series' format (else the axis' format, else the automatic format), as
  the tooltips do: "13 910 kWh" instead of `1,391E+04`. The `<desc>` text of most charts changes.
- Bootstrap themes: charts follow `data-bs-theme="dark"` and `data-bs-theme="light"` on an ancestor, like `data-theme`,
  so apps with Bootstrap's color mode toggle get the right chart colors (canvas charts repaint on the switch too).
- RioCharts.Blazor depends on `Microsoft.AspNetCore.Components.Web` 10.0.0 for .NET 10 (was 10.0.12), the lowest
  version it supports, so apps with central package management no longer have to raise their own ASP.NET Core pins.
- Docs: `AxisOptions.Format` and the series' `Format` say how they relate: a series without a format uses its axis'
  format; a series' format never changes the axis.

## 0.6.2-preview (2026-11-24)

- **Breaking:** the sort enum `SortOrder` is now `ChartSort` (`Sort="ChartSort.Descending"`), since `SortOrder` also
  exists in other libraries (Radzen, Microsoft.Data.SqlClient) and was ambiguous when both namespaces were imported.
  JSON is unchanged (`"sort": "ascending|descending"`).

## 0.5.23-preview (2026-11-24)

- Funnel charts: `FunnelSeries` (`"type": "funnel"` in JSON, also `conversionFunnel`, `salesFunnel` and `pipeline`)
  draws one segment per stage, top to bottom in the order of the items, each as wide as its share of the largest stage
  and narrowing to the next, in a color of its own. Larger stages are also taller, while every stage keeps room for its
  label. Each segment shows its value and its share of the stage before; its
  stage names sit in a column on the left, each with a thin line to its segment. The tooltip adds the share of the first stage.
  `Aggregate` combines items per stage, `Color` makes it one color, `ColorValue` colors a stage, and selection outlines a
  stage. New texts: `ChartTexts.FunnelChart`, `FunnelOfFirst` and `FunnelOfPrevious` in all built-in languages. Docs: a
  Funnels page and a gallery card.
- Calendar heatmaps: `CalendarSeries` (`"type": "calendar"` in JSON, also `calendarHeatmap` and `contributions`)
  draws a square per day, weeks as columns and weekdays as rows, colored like a heatmap (`Max`, `Midpoint`,
  `BelowColor`). Items on the same day add up, or combine with `Aggregate`; without a `YValue` each day counts its
  items. Days follow the chart's `TimeZone`, and the week starts on the culture's first day. Up to a year is one
  block; longer data is one block per year. Clicking a day selects its items. New texts: `ChartTexts.CalendarChart`
  and `CalendarDays` in all built-in languages. Docs: a Calendar heatmap page and a gallery card.
  **Breaking (JSON):** `"type": "calendar"` used to mean a plain heatmap; it is now the calendar heatmap.
- Docs: the site now shows the latest package on NuGet in its header badge, and says in the footer when it runs a
  newer build from master (Nerdbank.GitVersioning numbers every master build, so the site said 0.5.21-preview while
  NuGet had 0.5.2-preview); the docs project records the newest release tag at build time. Also documented: times and
  numbers on x are sorted by the chart (no need to sort `Items`), and what a click on a line hits (within 16 px of a point).
- Axis colors: `AxisOptions.Color` (`"color"`) colors the tick labels and title of a y axis, and `SeriesColor = true`
  (`"seriesColor"`) takes the color of the first visible series on the axis, so with one axis per series each axis
  matches its line.
- Sorting by aggregated values: `Sort` on `BarSeries`, `LineSeries` and `AreaSeries` (`SortOrder.Descending` for largest
  first) orders a category axis by the series' values after `Aggregate`, e.g. countries by their count. In JSON
  definitions `"sort"` now orders the category axis the same way (before, only the points were reordered, which another
  series could undo). The Razor export writes `Sort` instead of a "do this in the query" note, unless there is a `limit`.
- Tooltip time format: `AxisOptions.TooltipFormat` (`"tooltipFormat"`) on the x axis formats the x value in tooltip
  headers only (e.g. `"d MMM HH:mm"`), leaving the axis labels alone, and adds no time zone offset. Horizontal bar
  charts use their row labels in tooltips and ignore it.
- Point annotations and callouts can be clicked: `OnAnnotationClick` now fires for a click on a pin's marker, label
  or callout box, also when the pin sits on a data point (before, the point under it won and only `OnPointClick`
  fired). A clickable marker gets a larger, invisible hit area. Lets users remove a pin by clicking the pin itself.
- Bars no longer fill the chart when there are only one to three categories: a group of bars takes at most a fifth
  of the plot (as with four categories), centered on its band. `BarSeries.MaxBarWidth` (`"maxBarWidth"` in JSON) caps
  each bar in pixels; grouped bars stay side by side. Histograms, box plots and candles keep their widths. A behavior
  change for bar charts with fewer than four categories. Docs: a "Bar width" example on the Bars page.
- Dots on every point: `PointHighlight.All` (`"highlight": "all"`) marks each point of a line or area, for sparse data
  (none beyond 1000 visible points). `MarkerSize` now also works on `LineSeries` and `AreaSeries`: the diameter of
  their highlight dots. Dots on every point default to 7 px across a 2 px line. Docs: a "Dots on the points" example.
- Several y axes on one side no longer overlap: an axis that is not next to the plot gets a column as wide as its
  title (up to a fifth of the chart, shortened with "…" beyond that), so the titles above the axes sit side by side
  instead of on top of each other. Charts with one axis per side are unchanged.
- Category labels that do not fit side by side now slope at 45 degrees, so every category keeps its label; before,
  only every n-th label was shown. Long rotated labels are shortened with "…". `AxisOptions.LabelRotation`
  (`"labelRotation"` in JSON) sets the angle (0 to 90); `LabelRotation = 0` keeps the old behavior (horizontal, every
  n-th label). Heatmap columns keep horizontal labels. A behavior change for bar and category charts with crowded labels.
  Docs: a "Category labels" example on the Axes page.
- Docs and demo: a "Europe only" world map example that opens zoomed into Europe (`TreemapPath="Europe"`).

## 0.5.2-preview (2026-11-24)

- Time buckets follow the display time zone: with `TimeZone` on the chart (`"timeZone"` in JSON), `Bucket`
  (`"timeBucket"`) groups on wall-clock time in that zone, so a day runs from midnight to midnight there and a day with a
  daylight saving change is 23 or 25 hours long. Before, buckets used the times as given (a behavior change for charts
  that set both). Bucket starts are
  DateTimeOffsets in the zone. This applies to line, area and bar series, candles from raw readings and candles merged
  when zoomed out. `"local"` regroups once the browser's zone is known. A definition warns when bucketed times have no
  zone and `unspecifiedTimes` is not set. New in Core: `TimeConversion.Floor`, `TimeConversion.For`, `TimeBuckets.Floor`
  with a zone, an optional `zone` on `SeriesData.FromTimeBuckets` and `FromCandleBuckets`, and `viewerTimeZone` on
  `ChartDefinitionBinder.Bind`. Docs: a "Time buckets in the display zone" example on the Axes page.
- Selected points now show on horizontal bars, box plots, waterfalls and dumbbells, heatmap cells, pie and donut slices
  and radial bars, as an outline. Before, clicks there selected items and raised the events but drew nothing. The grouped
  "Other" slice is not outlined. Docs: a "Selection on any chart" example on the Clicks and selection page.
- Log x axes: `Scale = ScaleType.Log` on `XAxis` (`"x": { "scale": "log" }` in JSON) for numbers under lines,
  areas and scatter points, also together with a log y axis. Points at x zero or below are left out with a
  warning; zoom, pan and range selection keep ratios. Bars keep a linear x axis, with a warning (before, any log
  x axis was linear with a warning). Fixed: a draggable x line on a log scale got the wrong position for dragging.
  Docs: a log-log example on the Axes page.
- Horizontal box plots and waterfalls: `Horizontal="true"` on the chart (`"horizontal": true` in JSON) now lays
  `BoxPlotSeries` and `WaterfallSeries` on their side, with the categories down the left, first on top, as for bars.
  They share a row with bar series in slots. Docs: an example on the Box plots and Waterfall pages.
- Diverging colors on heatmaps and maps: `Midpoint` on `HeatmapSeries` and `MapSeries` (`"midpoint"` in JSON)
  colors values above it in the series color and values below it in `BelowColor` (`"belowColor"`, default
  `--rio-negative`), each stronger the further it is from the midpoint. For changes (0) or values around a normal
  level. The color scale shows the lowest value, the midpoint and the highest. New in Core: `SeriesOptions.Midpoint`
  and `BelowColor`. Docs: an example on the Heatmap and World maps pages.
- Map projections: `Projection` on `RioChart` (and `ChartDefinition`, `"projection"` in JSON) picks
  `MapProjection.EqualEarth` (default, equal-area) or `MapProjection.Mercator`, the projection of web
  maps, cut at ±85°. New in Core: `MapProjection` and `RioCharts.Core.Geo.Mercator`.
- Fixed: a map zoomed into Antarctica (`TreemapPath="AQ"`) without a value for it drew no land.
- Docs site: Microsoft Clarity usage analytics on https://riocharts.com (not on localhost), and a
  Privacy page (linked from the footer) that says what it records.
- Docs site: every page is prerendered to static HTML when the site is published, so search engines
  get its text, its own title and description and a canonical URL without running the app; Blazor
  starts on top of it as before. Also `sitemap.xml` and `robots.txt`, and page titles end in
  "RioCharts for Blazor and .NET". A page's description is its intro paragraph (whole sentences),
  and the intros now open with what the page is about.

## 0.4.1-preview (2026-11-23)

- World maps: `MapSeries` colors each country by its value (`XValue` an ISO 3166 code such as "SE" or
  "SWE", or an English name), the color following each value's rank unless `Max` is set; a color scale
  shows the range. `MapBubbleSeries` puts a bubble at each item's `Latitude` and `Longitude`, sized by
  value; on the world map and a continent the places in one country add up to one bubble
  (`GroupByCountry`). A click zooms in one level, from the world to the country's continent and on to
  the country, with a path bar back ("World › Europe › Sweden"); `TreemapPath` binds the area shown
  ("Europe" or "SE"), and countries outside the area fade. The Equal Earth projection and Natural
  Earth's 1:110m country outlines (public domain, embedded in Core; `tools/WorldMapData.cs` makes the
  file). JSON definitions: `"type": "map"` (also `choropleth`, `worldMap`) and `"mapBubble"` (also
  `bubbleMap`) with new `latitude`, `longitude` and `groupByCountry` fields. New in Core: `SeriesType.Map`
  and `MapBubble`, the `RioCharts.Core.Geo` namespace (`WorldMap`, `GeoRegion`, `GeoContinent`,
  `EqualEarth`), `SeriesData.Latitudes`, `Longitudes` and `WithLocations`, `LayoutOptions.MapRegion` and
  `InteractiveMap`, `ChartLayoutResult.MapRegion`, `TooltipSeries.Shapes`, `NodeInteraction.Focusable`,
  `ChartTexts.Map` and `MapWorld`. Docs: a World maps page and a gallery tile.
- New default colors for `--rio-positive` and `--rio-negative`: emerald and rose (light `#059669`
  and `#e11d48`, dark `#34d399` and `#fb7185`), in the browser and in exports. They color
  waterfall rises and falls, candlesticks and anything colored with the tokens. Set the public
  variables to keep the old ones (`#2f9e6e` and `#d6485a`).
- Dumbbell charts: `DumbbellSeries` compares two values per category, e.g. before and after or plan
  and actual: `FromValue` is the first (a hollow dot), `YValue` the second (a filled dot), joined by
  a line. Upright, or as rows with `Horizontal="true"` on the chart; the value axis fits the values
  instead of starting at zero. The tooltip shows "22 → 35 (+13)", `DataLabels` writes both values,
  `ColorValue` colors the second dot, and the legend shows a small dumbbell. JSON definitions:
  `"type": "dumbbell"` (also `connectedDot`, `dotPlot`) with a new `from` field. New in Core:
  `SeriesType.Dumbbell`, `SeriesOptions.From`. Docs: a Dumbbell charts page and a gallery tile.
- Error bars on bar, line and scatter series: `ErrorValue` gives each item's plus-or-minus amount
  (e.g. a standard deviation), `Error` one amount for every point, and `ErrorLowValue` with
  `ErrorHighValue` the ends of each error bar (e.g. a confidence interval). They are drawn as a capped
  line from low to high, also across horizontal bars and on top of stacked segments; the axis makes
  room for them and the tooltip shows "74 ± 6" or "74 (66 – 84)". JSON definitions: `error`,
  `errorField`, `errorLow` and `errorHigh`. New in Core: `SeriesData.ErrorLow`, `ErrorHigh` and
  `WithErrors`, `SeriesOptions.Error`, `ErrorField`, `ErrorLow` and `ErrorHigh`. In Blazor,
  `LineSeries`, `BarSeries` and `ScatterSeries` now derive from the new `ErrorBarSeriesBase<TItem>`.
  Docs: an Error bars page.
- Bullet charts: `BulletSeries` shows each value as a bar against its target in a row of its own,
  over tinted ranges (`ColorBands`; the bar takes the color of the range it is in). Each series has
  its own scale from `Min` to `Max` with tick labels, so measures in different units can share a
  chart: one series per measure with a `Value` and a `Target`, or Items with `XValue`, `YValue`
  and `TargetValue` for a row per item. JSON definitions: `"type": "bullet"` with a new
  `targetField` (or `target`). New in Core: `SeriesType.Bullet`, `SeriesData.Targets` and
  `WithTargets`, `SeriesOptions.TargetField`, `ChartTexts.BulletChart`. Docs: a Bullet charts page
  and a gallery tile.
- Gauges: `GaugeSeries` shows one value on a scale from `Min` (default 0) to `Max`, as an arc with
  the value written large in the middle, min and max at the ends and the label under it. Give it a
  `Value`, or Items with `YValue` (and `XValue` for the labels) for a gauge per item, laid out in a
  grid. `ColorBands` color the scale's ranges in a thin ring and color the value by the range it is
  in; `Target` marks a target and adds it to the tooltip. `StartAngle` and `EndAngle` set the
  scale (default -120° to 120°; -90° and 90° make a half circle). JSON definitions:
  `"type": "gauge"` (also `meter`, `dial`) with `min`, `max` and `target`; without `x` it shows
  one value from the rows (the last, or the `aggregate`). New in Core: `SeriesType.Gauge`,
  `SeriesOptions.Min` and `Target`, `ChartTexts.GaugeChart` and `Target`. Docs: a Gauges page and
  a gallery tile.
- **Breaking:** `"type": "gauge"` in JSON definitions now makes a gauge; it was read as a radial bar.

- Range bars and timelines: `RangeBarSeries` draws a bar from each item's `StartValue` to its
  `EndValue` (DateTime, DateTimeOffset, DateOnly or numbers) in the row `RowValue` gives, e.g. a
  project schedule or what each machine was doing through a shift. Rows are listed in the order
  they first appear; several series share the rows, so a state timeline is one series per state.
  The tooltip shows the row, start, end and duration ("2 h 30 min", in the chart's language);
  `DataLabels` writes the duration in the bar; x reference lines and bands mark times such as now;
  zoom works. JSON definitions: `"type": "rangeBar"` (also `timeline`, `gantt`) with `"row"`,
  `"start"` and `"end"` fields, and `groupBy` for one series per state. New in Core:
  `SeriesType.RangeBar`, `SeriesData.Rows`, `SeriesData.FromRanges` and `WithRows`,
  `SeriesOptions.Row`, `Start` and `End`, `ChartTexts.RangeBarSummary` and `DurationUnits`. Docs:
  a Range bars and timelines page and a gallery tile.

- Waterfall charts: `WaterfallSeries` shows how a start value becomes an end value, e.g. a month's
  result from revenue through costs. Each item is a change, drawn as a bar from the running total
  before it to the one after, green when it rises and red when it falls (`--rio-positive` and
  `--rio-negative`); items marked with `IsTotal` are totals (and subtotals) from zero to the
  running total, in the series color. Thin lines connect each bar's end to the next. The tooltip
  shows the change and the running total after it. JSON definitions: `"type": "waterfall"` (also
  `bridge`) with `"total"` naming the field that marks total rows. New in Core:
  `SeriesType.Waterfall`, `SeriesOptions.Total`, `SeriesData.Totals` and `SeriesData.WithTotals`.
  Docs: a Waterfall page with two examples.
- Histograms: `HistogramSeries` counts values in equal-width bins and draws them as bars that
  touch, e.g. response times. Give one item per value with the value as `XValue`; the bins get
  round edges, picked from the data, or set `BinWidth` or `BinCount`. The tooltip shows the bin's
  range and count, a click gives its items, and several histograms overlay see-through. JSON
  definitions: `"type": "histogram"` with a numeric `x` and optional `binWidth` or `binCount`;
  with `groupBy` the groups share their bins. New in Core: `SeriesType.Histogram`, `Bins`,
  `SeriesData.FromBins`, `SeriesOptions.BinWidth` and `BinCount`, `ChartTexts.HistogramPeak`.
  Docs: a Histogram page.
- Bubble charts: `ScatterSeries` with `SizeValue` sizes each marker by a third measure. A
  bubble's area is proportional to its size, all bubble series in a chart share one size scale,
  large bubbles are drawn first, and the axes leave room for bubbles at their ends. `MarkerSize`
  sets the largest bubble's diameter (default from the chart size); `SizeName` and `SizeFormat`
  label the size in the tooltip, which highlights the bubble with a ring. Sizes of zero or less
  are not drawn; aggregated points add up their sizes. JSON definitions: `"type": "bubble"`
  (scatter) with `"size"` naming the size field, and `"sizeName"` and `"sizeFormat"`; `"auto"`
  with a size is a bubble chart. New in Core: `SeriesOptions.Size`, `SizeName` and `SizeFormat`,
  `SeriesData.Sizes` and `SeriesData.WithSizes`, `ChartTexts.Size`. Docs: a Bubbles example on
  the Scatter and bubbles page, and a gallery tile.
- Size legend for bubble charts: nested circles for up to three round sizes (e.g. 100, 500 and
  2,000) at their real size, with their values and the size name, right of the plot (under a
  right legend). Shown when the chart is at least 360 px wide and has room for a legend;
  `LegendOptions.Sizes` (`"legend": { "sizes": false }`) turns it off or on.
- Docs: a chart gallery with a live tile per chart type; Compact charts moved to Features.
- **Breaking:** `ScatterSeries.MarkerSize` is `double?` (null: 5 px for markers, automatic for
  bubbles).

## 0.3.1-preview (2026-11-23)

The chart model is renamed to *chart definition* (breaking; the JSON format is unchanged).
Logarithmic y axes, 100 % stacked charts, time buckets on line, area and bar series, compact mode
for every chart type, candlesticks in the series color, a Reset zoom icon in the top row, and a
switch to turn motion off.

- Motion can be turned off: `Animate="false"` on `RioChart` turns off the series' entry fade and
  the short fades of the tooltip, buttons and dimmed series. The CSS variable `--rio-enter-duration`
  sets the entry fade's length (default `0.35s`, `0s` turns it off). `prefers-reduced-motion` now
  turns off all of these, not only the entry fade and the dimming. The Theming page explains what
  moves and what doesn't (data changes, zoom and streaming never animate).

- Docs: the "Tooltips, clicks and zoom" page is split into four pages (Tooltips; Clicks and
  selection; Zoom and pan; Keyboard access), with one feature per example. The old
  `/interaction` address opens the Tooltips page.

- The Reset zoom button is an icon (arrows out to the corners) like the download button, with
  `ChartTexts.ResetZoom` as its tooltip and accessible name. It moves to the top row, above the
  plot and next to the download button, when there is room there (a chart with a title, a top
  legend or a y-axis title), so it no longer covers the data. A chart with nothing above the plot
  keeps it in the plot's top right corner. New: `ChartLayoutResult.TopRowFree`.

- Compact pies, donuts, radial bars, radar charts and treemaps: `Compact="true"` now works for
  every chart type. Round charts and treemaps drop their labels, legend, title and the donut's
  center total and fill the box, keeping the tooltip, so a 48 px donut or progress ring sits next to
  a number. Before, these charts ignored `Compact`. They also turn compact when auto-compact makes a
  chart compact (below 120 × 60 px), so a very small pie no longer tries to fit slice labels. The
  docs' compact page has examples of every chart type.

- Candlesticks are drawn in the series color, matching the legend and the tooltip: rising candles
  lightly filled, falling ones solid. Before, they were always green and red, so they did not match
  the series color and two candle series looked the same. `DirectionColors="true"` on
  `CandlestickSeries` (`"directionColors": true` in a chart definition) brings back green and red,
  with the tooltip dot in each candle's color. The tooltip's change is in percent only with
  `DirectionColors` (a percentage of a temperature means nothing).

- **Breaking:** the chart model is now called a *chart definition*, and its parts are options.
  Renamed: `ChartSpec` → `ChartDefinition`, `AxisSpec` → `AxisOptions`, `SeriesSpec` →
  `SeriesOptions`, `LegendSpec` → `LegendOptions`, `TooltipSpec` → `TooltipOptions`,
  `AnnotationSpec` → `Annotation`, `FilterSpec` → `Filter`, `ChartSpecJson` →
  `ChartDefinitionJson`, `ChartSpecBinder` → `ChartDefinitionBinder`, `SpecParseResult` /
  `SpecBindResult` / `SpecError` → `DefinitionParseResult` / `DefinitionBindResult` /
  `DefinitionError` (their `Spec` property is now `Definition`), and the namespace
  `RioCharts.Core.Specs` → `RioCharts.Core.Definitions`. On `<RioChart>`: `Spec` → `Definition`,
  `SpecErrors` → `DefinitionErrors`, `GetSpec()` → `GetDefinition()`. `ChartRazor.FromSpec` →
  `FromDefinition`; `ChartToolResult.Spec` → `Definition`; series and annotation components
  override `CreateOptions` / `CreateAnnotation` instead of `CreateSpec`. The create_chart,
  render_chart and get_razor tools take a `definition` argument instead of `spec`. The JSON
  format itself is unchanged. The docs page moved to `/definitions` (`/specs` still works).

- 100 % stacked charts: `AxisOptions.Stacking = StackMode.Percent` on the y axis stacks its bar,
  line and area series to 100 %, showing each series' share per x value (horizontal bars too).
  Series without a `Stack` name are stacked together; the axis is labelled in percent and the
  tooltip shows the value and its share. JSON definitions: `"y": {"stacking": "percent"}`, or the types
  `stackedBar100` and `stackedArea100`. Docs: a "100 % stacked bars" example on Bars and stacking.
- Time buckets on line, area and bar series: `Bucket="TimeBucket.Day"` (or Minute, Hour, Week,
  Month, Quarter, Year) groups items with a time x into one point per bucket, at the bucket's
  start, combined with `Aggregate` (average when not set, as in JSON definitions) or `YAggregate`.
  Before, only candlesticks and JSON definitions had buckets; series components grouped only items with
  exactly the same x. A click gives the bucket's items, as for other aggregated points.
- `TimeBucket.Auto` picks the bucket from the data's time span: the one that gives closest to 50
  buckets (weeks for a year of daily data, hours for a day). It works for line, area, bar and
  candlestick series and in JSON definitions (`"timeBucket": "auto"`, which adds a warning saying what
  it chose). New in Core: `TimeBuckets.ForSpan`, `TimeBuckets.Resolve` and
  `SeriesData.FromTimeBuckets`; `TimeBuckets.Floor` now also takes a `DateOnly` and throws for
  `Auto` (resolve it first).
- Definition → Razor writes `Bucket` and `Aggregate` for line, area and bar series with a `timeBucket`
  instead of a comment to do it in the query.
- Docs: a "Bars per time bucket" example on Bars and stacking, with a switch between hour, day and
  auto; `docs/chart-types.md` lists supported and candidate chart types.

- **Breaking:** `LinearScale` (RioCharts.Core.Scales) is renamed `ContinuousScale`: it now also
  does log axes, so the old name no longer fit. Only the name changes (`ChartLayoutResult.XScale`,
  `YScale` and `YScales` have the new type); code that names the type needs the new name.
- Logarithmic y axes: `AxisOptions.Scale = ScaleType.Log` (`"scale": "log"` in JSON definitions) for data
  that spans several powers of ten. Ticks are powers of ten (with 2 and 5 between them for short
  ranges), labelled 0.01, 1, 1k, 5M. Bars and areas start at the bottom of the axis; values of zero
  or below are left out (gaps) with a warning. Draggable reference lines drag in log units. Not for
  x axes yet (a warning; the axis stays linear). Docs: a "Logarithmic axis" example on Axes and
  time, with a switch to linear. `ContinuousScale.Log`, `ContinuousScale.IsLog`, `NiceTicks.LogDomain`,
  `NiceTicks.LogTicks` and `NumberFormatter.ForLogTicks` are new in Core; `DragHandle` has a new
  `Log` parameter (optional, last).

- README, NuGet README and CONTRIBUTING.md say how RioCharts is made: human-led, AI-built (the
  design is decided by people; most code is written by AI coding agents, then tested and
  snapshot-checked).
- Fix: on iPhone and iPad, holding a finger on a chart to read the tooltip no longer selects an
  axis label after a moment (Safari needs `-webkit-user-select`), and no callout menu opens.
- Docs: Lines and areas has a "Numbers on the x axis" example (response time against concurrent
  users in a load test, with an x reference line), so line charts are not shown only over time.
- Docs: "Negative values" examples on Lines and areas (daily net cash flow as an area, red below
  zero with `ColorBands`) and on Bars (result per month with loss months).
- Fix: bar data labels at the ends of the y axis are no longer dropped. A bar ending close to the
  top or bottom of the axis (e.g. −18 on an axis to −20) lost its label when the label did not fit
  inside the bar; the axis now gets one more tick step on that side. Charts with data labels on
  bars near the axis ends get a slightly larger y range (unless `Min`/`Max` is set).

## 0.2.8-preview (2026-11-22)

- RioCharts is presented as charts for .NET, not only Blazor: one chart model, interactive in
  Blazor, PNG and SVG on the server, and created by AI agents. The docs start page shows the three
  outputs side by side; the title, link preview card, READMEs and llms.txt follow.
- README rewritten as a short front page: a picture of four charts drawn by RioCharts.Skia (light
  and dark, made by `tools/ReadmeImage.cs`), one example each for Blazor, server images and AI
  agents, and the packages. Building, tests, the project layout and releasing moved to
  CONTRIBUTING.md. The package README on NuGet follows it (with the light picture, from GitHub).
- Docs: Getting started notes that RioCharts.Blazor works in .NET MAUI Blazor Hybrid apps
  (tested on Windows; Android and iOS not yet). The guide for coding agents (llms.txt, llms-full.txt,
  get_usage) says the same.

## 0.2.1-preview (2026-11-22)

The packages now target .NET 10 (LTS) and .NET 11. New chart types (radar, treemap with
drill-down, box plots, candlesticks), colors per item and by value, selection and more control
from code, a guide and MCP tools for coding agents, and the docs at https://riocharts.com.

- **Breaking (behavior):** `DownloadPngAsync`, `DownloadSvgAsync` and `DownloadCsvAsync` no longer
  throw `JSDisconnectedException` when the browser has disconnected; they do nothing (see below).
- Docs site: link previews (Teams, Slack, LinkedIn, X) show a card with the logo and a chart
  drawn by RioCharts.Skia (Open Graph tags; the image is made by `tools/SocialCard.cs`).
- Docs site: every page answers with status 200 at its own address (it was served by 404.html),
  so direct links, link previews and search engines see the pages.
- The docs site moved to https://riocharts.com (old joadan.github.io/RioCharts links redirect).
  Links in the READMEs, llms.txt, llms-full.txt and the AGENTS.md block point there, and so does
  the packages' project URL.
- Docs site: the `#` links on example headings stay on their page (they went to the start page).
- .NET 11: the packages target .NET 10 (LTS) and .NET 11; RioCharts.Blazor builds against
  ASP.NET Core 11 on .NET 11. riocharts-mcp runs on .NET 10 or, when only that is installed, .NET 11
  (`RollForward=Major`). Tests, the native AOT check and CI run on both. The docs site runs on
  .NET 11 (WebAssembly), the demo on .NET 10. Building from source
  needs both SDKs.
- `DownloadPngAsync`, `DownloadSvgAsync` and `DownloadCsvAsync` do nothing once the browser has
  disconnected, instead of throwing `JSDisconnectedException`.
- CSV and JSON data: a time like "2026-03-01T24:00" stays text on every framework (.NET 11's
  `DateTime.TryParse` accepts it as the next midnight, so it was read as a time there).
- Guide for coding agents: `llms.txt` and `llms-full.txt` on the docs site. llms-full.txt has setup,
  rules, which series to use, common mistakes, compiled examples and every component parameter
  and the types they use, generated from the code and XML docs by the Blazor tests (they fail
  when it is out of date; accept with `RIOCHARTS_ACCEPT_SNAPSHOTS=1`).
- A block to paste into an app's `AGENTS.md` (or `CLAUDE.md`, Copilot instructions) so coding
  agents read the guide first: on Getting started, in the README and in the NuGet README. The NuGet
  README now lists every series type.
- This repository's agent instructions moved from `CLAUDE.md` to `AGENTS.md` (read by Copilot,
  Codex, Cursor and others); `CLAUDE.md` imports it (`@AGENTS.md`).
- riocharts-mcp: `get_usage` returns that guide (the overview, or one component or type with
  `topic`), and `get_razor` turns a spec into code for a Blazor app: the `<RioChart>` markup, a
  record for the rows from the dataset's fields and, for inline data, the rows as a C# list. In
  RioCharts.AI: `RioChartsUsage`, `ChartTool.GetRazorAsync` (`ChartCodeResult`) and
  `ChartRazor.ItemRecord`, `ItemsList`, `ItemTypeName`, `ItemsName`.
- Docs site: the header badge shows the RioCharts version the site runs (e.g. `v0.1.73-preview`)
  and links to this changelog; the footer adds the commit it was built from.
- Pies: the "Other" slice's tooltip lists the slices it holds, and in both that tooltip and the
  "Other" legend tooltip the total and its parts look different: the total is a normal row, the
  parts are smaller, muted and indented under a thin line. Before, the legend tooltip was lines of
  plain text that looked alike, and the slice tooltip showed only the total.
  `TooltipSlice.Parts` (Core) holds the parts. The legend tooltip text for "Other" is now
  `Other<tab>total` followed by `• part<tab>value` lines.
- Pinch zoom on touch screens: on a `Zoomable` chart, two fingers zoom the x axis around them and
  pan when moved together, with a live preview; the range is applied when a finger lifts and linked
  charts follow, as with the mouse.
- Benchmarks (`benchmarks/RioCharts.Benchmarks`, BenchmarkDotNet): layout, items to columns, LTTB,
  SVG/PNG export and JSON specs, with a baseline in `benchmarks/README.md`.
- Faster chart layout for lines: 27% at 1k points, 47% at 100k (54% when zoomed). The screen reader
  texts no longer scan each series four times, the x extent reads only the first and last values,
  and series with the same x values share their tooltip x labels.
- The Test workflow checks the JS module's syntax (the component tests fake the module).
- Linked charts (same `Group`) line up their plots: each uses the widest y-axis labels in the
  group, so the same time sits at the same place in all of them and the crosshair runs in one
  vertical line. Before, a chart with narrower labels (e.g. "2k" under "400") started its plot
  further left. Core: `LayoutOptions.MinInsets` and `ChartLayoutResult.NeededInsets`.
- Selection: `Selection="SelectionMode.Points"` selects points and bars by clicking
  (Ctrl/Cmd/Shift+click adds or removes), `SelectionMode.Range` selects an x range by dragging.
  Bind `@bind-SelectedItems` and `@bind-SelectedRange`, handle `OnSelectionChanged`, or call
  `SelectItemsAsync`, `SelectRangeAsync`, `ClearSelectionAsync`, `GetSelectedItems`,
  `GetSelectedRange` and `GetItemsInRange`. Selected points get a marker (bars an outline), a
  range a light band. Core: `LayoutOptions.SelectedRange` and `SelectedPoints`.
- `ShowTooltipAsync(x)` and `HideTooltipAsync()` show and hide the crosshair and tooltip at an x
  value from code, e.g. when hovering a table row; linked charts follow.
- Series from code: `ShowSeriesAsync`, `HideSeriesAsync`, `ToggleSeriesAsync`, `IsSeriesVisible`,
  and `HighlightSeriesAsync(id)`, which fades the other series (null: none). Hovering or focusing a
  legend item now highlights its series the same way.
- `OnLegendClicking`: raised before a legend click toggles its series; set `Cancel` to do
  something else instead (e.g. show only that series).
- `ValueToPixel` and `PixelToValue` convert between data values and chart pixels, for placing
  your own elements over a chart.
- `ApplyAsync(changes)` runs several changes (zoom, selection, hidden series, …) and draws the
  chart once at the end.
- Box plots: `BoxPlotSeries` shows the spread of values per x: a box from the lower to the upper
  quartile with the median, whiskers to 1.5 box lengths and outliers as dots. Give one item per
  value (the boxes are computed per x) or precomputed boxes (`Q1Value`, `MedianValue`, `Q3Value`,
  `LowValue`, `HighValue`, optional `OutliersValue` and `CountValue`). Several series sit side by
  side; the tooltip lists the box's numbers. JSON specs: `"type": "boxPlot"`, with optional `q1`,
  `q3` and `high` fields (and `low`). Core: `SeriesType.BoxPlot`, `BoxSummary`, `BoxColumns`,
  `SeriesData.WithBox` and `FromBoxGroups`; new `ChartTexts` keys for the tooltip rows.
- Candlesticks: `CandlestickSeries` shows how a value moved within each period: a wick from low to
  high and a body from open to close, lightly filled when it rose and solid when it fell. Give raw
  readings with a `Bucket` (e.g. `TimeBucket.Hour`: first, highest, lowest and last reading per
  hour) or precomputed candles (`OpenValue`, `HighValue`, `LowValue`, `CloseValue`). When zoomed
  out, candles too narrow to see merge into longer calendar periods (hours, a day, a week, …) that
  keep the highs and lows. The tooltip
  shows open, high, low, close and the change. New theme tokens `--rio-positive` and
  `--rio-negative`. JSON specs: `"type": "candlestick"` (also `ohlc`) with `timeBucket`, or `open`,
  `high` and `low` fields. Core: `SeriesType.Candlestick`, `CandleSummary`, `CandleColumns`,
  `SeriesData.WithCandles` and `FromCandleBuckets`, `TimeBuckets.Floor`.
- Radar charts: `RadarSeries` draws one spoke per category (x), clockwise from 12 o'clock, and a
  lightly filled shape per series on a value scale from zero shared by all spokes (fix it with the
  y axis `Min`/`Max`). Hovering a spoke shows every series' value on it; the legend lists series.
  A missing value leaves the shape open instead of pulling it to the center. Long category names
  are shortened with "…". JSON specs: `"type": "radar"` (also `spider`). Core:
  `SeriesType.Radar`, `TooltipModel.Radar` (`RadarGeometry`), `TooltipSeries.Spokes`; new
  `ChartTexts.RadarChart`.
- Treemaps: `TreemapSeries` shows how a total splits into many parts as rectangles sized by value
  (squarified), nested by group. `XValue` is each item's path (`"Asia/India"`, `PathSeparator` to
  change the "/"), or its name with `ParentValue` for a parent-child list. Groups get a header
  with their name and total when there is room; colors and legend items follow the top-level
  groups: hovering a legend item highlights its group, and clicking it leaves it out. `GroupSmallItems` gathers small items into "Other" per
  group. The tooltip shows the path, the value and its share of the group and of the total. Zero
  and negative values are left out (the screen reader text says how many). JSON specs:
  `"type": "treemap"` with `"path": ["continent", "country"]` or an x path. Core:
  `SeriesType.Treemap`, `SeriesSpec.Path` and `PathSeparator`, `TooltipSeries.CellHeights` and
  `PointColors`; new `ChartTexts` keys `Treemap`, `ShareOfGroup`, `ShareOfTotal` and
  `TreemapLeftOut`.
- Treemap drill-down: click a group to show only it (anywhere in it, unless items take clicks
  with `OnPointClick` or point selection: then its header or frame), with its children in their
  own colors and a path bar ("All › Asia") to go back up. From code: `@bind-TreemapPath`
  (e.g. to keep it in the URL), `DrillDownAsync(path)`, `GetTreemapPath()` and `OnDrillDown`.
  `VisibleLevels` (e.g. 2) draws that many levels at a time below the group shown: deeper groups
  show as one cell with their total and open with a click (JSON: `"visibleLevels"`). Core: `LayoutOptions.TreemapPath` and `InteractiveTreemap`,
  `ChartLayoutResult.TreemapPath`, scene interactions of kind "treemap"; new `ChartTexts` keys
  `TreemapAll`, `TreemapShow` and `TreemapPathLabel`.
- Colors by value: `ColorBands` (e.g. `[new ColorBand { Above = 120, Color = "--rio-negative" }]`)
  colors a line or area where it runs in a band, changing exactly where it crosses the edge (also
  between points); bars and scatter points take the color of the band their value is in, and the
  tooltip dot follows. `Above`, `Below` or both; later bands win; `ColorValue` wins over bands.
  JSON specs: `"colorBands"`. The canvas layer clips shapes to their group (`CanvasOp.Cl`).
- Colors per item: `ColorValue` on every series gives an item its own color, e.g.
  `o => o.Late ? "--rio-negative" : null` (a CSS color or theme token; null keeps the series
  color). Bars (also horizontal and stacked), scatter markers, pie slices (and their legend
  swatch), radial bars and treemap items take it; lines and areas mark the point with a dot; the
  tooltip dot follows. Aggregated points take their first item's color. JSON specs:
  `"colorField"`. Core: `SeriesData.Colors`, `WithColors` and `ColorAt`, `SeriesSpec.ColorField`.
- Radar: the scale values sit above the shapes on a light backing, so a shape crossing the first
  spoke no longer covers them, and `ShowTooltipAsync("Battery")` shows that spoke's tooltip
  (before, it did nothing on radar charts).
- Pies, donuts and radial bars: the labels of the other slices fade too when a legend item is
  hovered.
- Linked charts (same `Group`) follow a zoom set from code: a bound `VisibleRange` changed by the
  parent, `ZoomToAsync`, `ResetZoomAsync` and `PanAsync`. Before, only the chart it was set on
  zoomed; drag, pan and wheel zooms already reached the others.
- Box plots and candlesticks: clicking anywhere on a box or candle selects it (and raises
  `OnPointClick`). Before, they were hit-tested as points at the category's center and median,
  ignoring each series' own slot, so most clicks on a box missed.
- Pies, donuts and radial bars: hovering a legend item highlights its slice or bar (in every ring)
  and fades the others; before, nothing happened, as the legend lists categories while the chart
  only had one highlightable group per series. Slices and radial bars are now scene groups keyed
  by category. With `SeriesLayer="Canvas"`, only the plot's top-level series groups move to the
  canvas (nested keyed groups stay with their parent).
- Shared tooltips with irregular readings: a line whose nearest point was a little too far from
  the hovered time (e.g. readings logged on change, or a silence) was left out of the tooltip,
  although its line runs through that time. Its nearest point is listed now, unless a gap or the
  end of the line lies between.
- No more native "Chart" tooltip over the whole chart: the SVG's `<title>` is gone (`aria-label`
  still names the chart for screen readers).
- Clicking a heatmap cell anywhere in it counts as a click on it (before, only near its center).
- JSON specs with `timeBucket`: bucketed DateTime values were turned into DateTimeOffsets with the
  machine's local offset; they stay DateTimes now.

## 0.1.50-preview (2026-11-21)

The first release with notes: everything since the start, restructured to the new design
([Design.md](Design.md)), milestones 1 to 6. The earlier previews on NuGet, 0.1.2-preview and
0.1.14-preview, were snapshots of this work; the API changes listed as breaking below are
breaking for them.

### Blazor

- API review before the first release:
  - **Breaking:** the JS callbacks (`OnPointClicked`, `OnZoom`, `OnZoomReset`, `OnResize`,
    `OnTooltipHover`, `OnAnnotationDragged`) are no longer public methods on `RioChart`; the JS
    module calls a private callback object. Use the events (`OnPointClick`, `VisibleRangeChanged`,
    `OnAnnotationChanged`, …) and `ZoomToAsync`/`ResetZoomAsync`.
  - **Breaking:** rendering internals are internal: `SvgSceneRenderer`, `SvgWriter`,
    `CanvasSeriesWriter` (Blazor), `CoordinateSystem` and `ChartSpecJson.Options` (Core; use
    `ChartSpecJson.Parse`/`Serialize`, which fill in defaults), `SvgExporter.N`/`PathData` and
    `SkiaRenderer.ParseColor`/`ToSkPath` (Skia), and `Spec`/`ItemList` on series and annotation
    components.
  - **Breaking:** `ChartTexts.Format(template, provider, count, fallback, args)` is internal;
    `texts.Fill(key, provider, args)` fills one of a set's templates with the English fallback.
  - **Breaking:** `ExportOptions.Scale` is a `double` (was `float`), like
    `ChartImageOptions.Scale`; `SkiaRenderer.Encode` takes a `double` scale, and a scale that is not
    positive draws at 1.
  - **Breaking:** `PieSeries.InnerRadius`/`StartAngle` and `RadialBarSeries.StartAngle`/`EndAngle`
    are `double?` like the spec: null is the chart's default. This also fixes nested pie rings
    without an `InnerRadius`: the innermost had no hole, unlike the same chart from a JSON spec (0.4).
  - Every public type and member has an XML doc comment, and the build now warns about missing
    ones (CS1591).
- **Breaking:** the `<Chart>` component is renamed to `<RioChart>` (`RioChart<TItem>`), so it does
  not clash with an app's own `Chart` types or other libraries. Series and annotation components
  keep their names. `ChartRazor` now generates `<RioChart>`.
- Horizontal bars (`Horizontal="true"` on `RioChart`, `ChartSpec.Horizontal`, `"horizontal": true`
  or `"type": "horizontalBar"` in JSON): categories down the side (first on top, so sorted data
  reads as a ranking), values along the bottom with vertical grid lines. Grouped or stacked bars,
  negatives to the left, values at the bar ends, long names shortened with "…" (full in the
  tooltip), value lines and bands across the rows with their labels above. `YAxis` formats the
  values. Hover outlines a bar. Docs: a horizontal example on the Bars page.
- Range areas (`<RangeAreaSeries LowValue HighValue>`, `SeriesType.RangeArea`, `"rangeArea"` or
  `"range"` with a `"low"` field in JSON): a light band between a low and a high value per x,
  usually behind a line. `SeriesData` has an optional `Low` column (`WithLow`, in input order like
  the y values). The tooltip shows "low – high"; points missing either end are gaps; ranges are
  never stacked. When aggregating, the band keeps the lowest low (and in specs with average or sum,
  the highest high). Docs: a range example on Lines and areas.
- Heatmaps (`<HeatmapSeries>`, `SeriesType.Heatmap`, `"heatmap"` in JSON): every heatmap series
  is a row (named by the series; `groupBy` in JSON specs makes one row per value), its x values the
  columns (categories, or numbers and times with cells as wide as the data's spacing) and its y
  values the color: one hue, more opaque for higher values, so it works in light and dark themes
  and in exports. The legend is a color scale; `Max` fixes the full-color value, `DataLabels` writes
  values in the cells with contrast. Hover outlines a cell; arrow keys move between cells and rows.
  Docs: a Heatmap page (traffic by weekday and hour, conversion per channel).
- Samples: every example (docs site, demo app, MCP sample data, READMEs, doc comments and the JSON
  schema's example) now uses an online store (sessions, orders, revenue in €, stock, response times)
  instead of building climate data. The MCP sample's files are now `orders.csv`,
  `revenue-by-category.json` and `stores.csv`; the demo's export route is `/export/traffic.{svg|png}`.
- Scatter series (`<ScatterSeries>`, `SeriesType.Scatter`, `"scatter"` or `"points"` in JSON): a
  translucent marker per point (`MarkerSize`, default 5 px) and an optional dashed least-squares
  `TrendLine`. Numeric x axes get a nice range so points are not on the edge; the tooltip shows the
  nearest point in 2D with the x axis title ("Outdoor °C: -2.2"), so charts with scatter series are
  not shared. Legend swatch is a dot; the legend tooltip and compact summary give the number of
  points, the y range and whether y rises with x. Works with zoom, keyboard, canvas, export, Skia
  and spec-to-Razor. Docs: a Scatter page (outdoor compensation, energy signature).
- Fixed: interactive charts failed in published (trimmed) Blazor WebAssembly apps, including the
  docs site, with "ConstructorContainsNullParameterNames": the JS interop payloads were anonymous
  types serialized by reflection. They are now source-generated UTF-8 JSON (`Rendering/Interop.cs`),
  which is also native AOT safe. A test fails if a JS call gets anything but primitives or bytes.
- Legend tooltips: hovering or focusing a legend item shows a summary: a series' range, last
  value and trend (`ChartDescriber.DescribeSeries`), a slice's value and share, and for "Other"
  every slice it holds. Interactive charts show it in a card like the chart tooltip; exports and
  static pages get an SVG `<title>`. `LegendEntry.Tooltip` has the text.
- Pies: slices grouped by `GroupSmallSlices` are one "Other" legend item (in the slice's color)
  instead of listing each grouped slice; "Other" can be hidden from the legend like any slice
  (`ChartLayout.OtherSliceKey` in `HiddenSeries`).
- Visual snapshot tests: 18 reference charts (all series types, axes, annotations, time zones,
  compact, auto-compact, languages, edge cases) are compared as SVG with
  `tests/RioCharts.Tests/Snapshots`; a Test workflow runs all tests on Linux for every push.
- Auto-compact (`AutoCompact`, default on; `"autoCompact"` in JSON specs): as a normal chart
  gets small it leaves out the x axis title (below 180 px high), then the legend and y axis title
  (160 and 150 px high, or under 200 px wide), the title (120 px high) and the axis labels (x below
  90 px high, y below 200 px wide). A right legend moves to the top under 400 px wide, and an
  automatic legend taller than 30% of the chart is left out. Below 120 × 60 px the chart is laid out
  as a compact chart. Sizes scale with the font size. `LegendMode.Show` keeps the legend.
  `AutoCompact="false"` keeps everything at any size. Pie and radial bar charts leave out the
  legend and title the same way. Charts that are small today look different (less chrome).
- Trimming and native AOT: Core, Blazor, Skia and AI are marked `IsAotCompatible` and build
  without trimming or AOT warnings. Spec JSON uses source-generated metadata
  (`ChartSpecJson.Options`); `ChartSpecJson.Parse` fills in the defaults of properties missing from
  the JSON, which generated metadata cannot keep for `init` properties. Deserializing a
  `ChartSpec` yourself with `JsonSerializer` and `ChartSpecJson.Options` does not do that: use
  `Parse`. The AI tool's result JSON is source-generated too. `tests/RioCharts.AotSmoke` checks
  specs, binding, layout, texts, SVG/PNG export and the AI tool in a native AOT build (the "Native
  AOT" workflow runs it on Linux).
- Static server rendering and prerendering draw plain SVG (`RendererInfo.IsInteractive`): no
  tab stop, download button or hover layer, and canvas series are drawn as SVG until the page is
  interactive, so a prerendered canvas chart is no longer blank.
- Languages: the chart's own texts ("No data available", "Reset zoom", "Total", "Other", the
  download button, the chart description, axis and legend names and keyboard help for screen
  readers) are in `ChartTexts`, built in for English, Swedish, Norwegian, Danish, Finnish, German,
  French and Spanish and picked from the chart's `Culture` (else the current UI culture, then
  parent cultures, then English). Change texts with `Texts="ChartTexts.Swedish with { ... }"` or a
  cascaded `ChartTexts`; add a language with `ChartTexts.Register("pl", ...)`; load from resx or
  `IStringLocalizer` with `ChartTexts.From(key => ...)`. Templates take `{0}` placeholders and
  "one|other" forms for counts, and a broken template falls back to English. Also
  `LayoutOptions.Texts` and `ExportOptions.Texts` (Skia). The full description now says "trend
  rising/falling" instead of "trend increasing/decreasing".
- Compact charts (sparklines): `Compact="true"` on `RioChart` (`ChartSpec.Compact`, `"compact"` in
  JSON specs) draws no axes, grid, legend or title; the series fill the box with a small inset, the
  y range fits the data (bars keep zero), heights below 50 px are allowed, annotations keep their
  shape without text, and empty data draws nothing. Screen readers get a short summary ("Room:
  18.2 °C to 20.8 °C, last 19.4 °C, rising"), and keyboard navigation is off unless set.
- `Highlight` on line and area series (`SeriesSpec.Highlight`, `"highlight"` in JSON as a string
  or list): dots on the last, first, lowest and/or highest value, on any chart.
- `Interactive="false"` on `RioChart`: plain SVG without the JS module (no tooltip, hover, zoom,
  keyboard, download button or measuring; canvas series fall back to SVG). For many charts on a
  page; set `Width` for exact geometry (default layout width 640, compact 160).
- **Breaking:** `KeyboardNavigation` is now `bool?` (null: on, off for compact charts).
- Keyboard navigation (`KeyboardNavigation`, on by default): a chart with data is a tab stop
  (`role="application"`, a focus ring, instructions for screen readers). With it focused, arrow
  keys move between points and Up/Down between series (pies: between slices), Home/End and
  PageUp/PageDown jump; the crosshair and tooltip follow (and linked charts), each point is
  announced through a live region, Enter raises `OnPointClick` and Escape leaves. Handled in the
  browser from the points it already has. On `Zoomable` charts, + and - zoom 2x around the
  focused point (or the middle), Shift+Left/Right pans a fifth of the view and 0 shows all data,
  through the same zoom commands as the pointer (`OnZoomChanging`, `@bind-VisibleRange`, linked
  charts); the focus stays on the same x. The download menu also moves with Up/Down/Home/End.
- **Breaking (markup):** the chart's `<svg>` now has `role="application"` and `tabindex="0"`
  instead of `role="img"` when keyboard navigation is on; `KeyboardNavigation="false"` restores
  the old markup.
- Client-side export. `Exportable` adds a download button (top-right, shown on hover or focus) with
  a menu for PNG, SVG and CSV; `ExportFileName` names the files (default: the
  title). From code: `DownloadPngAsync`, `DownloadSvgAsync`, `DownloadCsvAsync`, and `ExportPngAsync`
  (`byte[]`), `ExportSvgAsync` (string) and `ExportCsv()` to get the content in .NET.
  `ChartImageOptions` sets the PNG `Scale` (default 2) and the `Background` (default the surface
  color). Images are made in the browser from the chart as drawn, so they keep the size, zoom,
  hidden series, canvas series layer and the page's CSS theme; images reach .NET as a stream, so
  Blazor Server's message size limit does not apply. Core: `ChartCsv` and `CsvOptions` (an x column
  and one column per series, invariant numbers and ISO 8601 times by default).
- Download menu: `ExportFormats` picks the formats it offers (`Png | Svg | Csv`, default all; with
  one format the button saves it directly, with none there is no button). `OnExporting` runs when
  the user picks a format, before the file is saved: change `FileName`, `ImageOptions` or
  `CsvOptions`, or set `Cancel` and handle the content yourself with `GetPngAsync`, `GetSvgAsync`
  or `GetCsv`, which make it only when called. Not raised for the export methods called from code.
- Fix: the Reset zoom button now resets every zoomable chart in the same `Group`, as
  double-click already did; before it reset only the chart it was on.
- Series components combine items with the same x into one point: `Aggregate` (`Sum`,
  `Average`, `Min`, `Max`, `Count` or `Last` of `YValue`) or `YAggregate`, a function of the
  group's items (e.g. `g => g.Sum(o => o.Amount)`), in the spirit of Blazor-ApexCharts. Grouping
  runs once per data change. `PointClickEventArgs.Items` holds every item behind a clicked point
  (the group, or just `Item`). Core: `SeriesData.FromGroups` and `Aggregation`.
- `ChartRazor` writes a spec's per-x `aggregate` as the series' `Aggregate` instead of a comment
  (with a `timeBucket` it stays a comment).
- Layout warns when a category, bar or pie series has the same x more than once and nothing
  combines them (the points are drawn on top of each other).
- Custom tooltips. `TooltipValue` on a series and `TooltipHeader` on the chart set the text of
  the value and the header from the hovered point (`TooltipPoint<TItem>`: x, y, item(s), default
  text); they run once per layout, so hover stays in the browser. `TooltipTemplate` renders any
  Razor in the tooltip card from a `TooltipContext<TItem>` (header, x and the hovered points);
  its content comes from .NET when the hovered x changes, one round trip behind on Blazor Server.
- Fixed: in a shared tooltip, a step line (`Curve="CurveType.Step"`) showed the value of its
  nearest point, not the one in effect, and was missing when its nearest point was far away
  (common with irregular data, e.g. a setpoint next to a sensor logged on change). It now shows
  the last point at or before the hovered x, marked at that point; the header comes
  from a series with a point at that x. Core: `TooltipSeries.Step`.
- Fixed: on time axes without a display time zone, `PointClickEventArgs.X` was a
  `DateTimeOffset` with the server's offset instead of a `DateTime`.
- Fixed: a point click on a live-data series could report the wrong point when the buffer had
  changed since the last layout.

### Tests

- Component tests with bUnit (`tests/RioCharts.Blazor.Tests`): the download menu and
  `OnExporting`, legend clicks and `@bind-HiddenSeries`, zoom binding and `OnZoomChanging`, point
  clicks on aggregated series, rendering without JS, empty and single-point data, spec errors and
  disposal. The JS module is faked in strict mode, so an unexpected JS call fails a test. The
  release workflow runs both test projects.

### Packaging

- NuGet packages for RioCharts.Core, .Blazor, .Skia, .AI and the `RioCharts.Mcp` tool, with a
  package README, symbols (`.snupkg`), Source Link and XML docs. The manual **Create Release**
  workflow (`.github/workflows/create-release.yml`) tests, packs and publishes them to nuget.org
  (Trusted Publishing), then tags the commit and creates a GitHub release. Versions come from
  `version.json` and the git height (Nerdbank.GitVersioning).
- Fixed: the `RioCharts.Mcp` tool package carried SkiaSharp's native Windows PDBs (about 100 MB
  each for x86, x64 and arm64). They made the package 162 MB and, not being portable PDBs, made
  nuget.org reject its symbol package (0.1.14-preview has no symbols). The tool now leaves native
  PDBs out (symbols 0.2 MB), and the release workflow checks that every PDB in a symbol package
  is portable before pushing.
- `RioCharts.Mcp` carries SkiaSharp's native library for the common platforms only: Windows x64,
  arm64 and x86, macOS, and Linux x64 and arm64 (glibc and musl). Dropped: 32-bit ARM and x86
  Linux, Android (Bionic), LoongArch and RISC-V. The package went from 162 MB to 45 MB. The
  libraries (`RioCharts.Skia`) still bring every platform SkiaSharp supports.

### AI

- **Breaking:** `ChartTool.ChartCreated` is raised for render_chart too (after the file is
  written, when `OutputDirectory` is set), so an app can show or keep the images an agent asks
  for without digging them out of the tool results. The new `ChartToolResult.Tool` says which tool
  made the chart. A handler that only wants create_chart charts checks `Tool`; a render_chart
  image can be SVG, with `Png` null.
- `render_chart` tool (`ChartTool.RenderChartAsync`, `AsRenderFunction`, and in
  `RioChartsMcpTools`): the same spec as `create_chart`, returned to the agent as a PNG or SVG
  image at the size and theme it asks for, e.g. for reports, emails or documents. Set
  `ChartToolOptions.OutputDirectory` to also save the images as files and return their paths.
- **Breaking:** `AsAIFunctions()` and `WithRioChartsTools` now include `render_chart`.
- New package `RioCharts.Mcp`: `riocharts-mcp`, a local MCP server over stdio, installed as a .NET
  tool, for agents such as Claude Code, Claude Desktop or GitHub Copilot. It offers render_chart,
  list_datasets and get_chart_schema; CSV and JSON files in `--data` are the datasets, images are
  saved to `--out`. Options for default size, theme and culture.
- `ChartDataset.FromCsv` (delimiter detection, quoted cells, decimal comma with `;` or tab) and
  `FolderDataSource` (one dataset per CSV or JSON file, read again when a file changes).
- `samples/RioCharts.Mcp.Sample`: sample data, `.mcp.json` (Claude Code), `.vscode/mcp.json`
  (VS Code) and example prompts for trying `riocharts-mcp`.

### Docs site

- Blazor WebAssembly docs site (`samples/RioCharts.Docs`) with a live example and its code for every
  feature, a JSON spec playground that runs in the browser, and pages on server export and AI
  agents. Published to GitHub Pages by `.github/workflows/docs.yml`.
- Redesigned docs site: a landing page (hero with a live chart, a gallery of live chart tiles,
  features, packages), a frosted header, a sidebar with an active marker, previous/next links,
  highlighted code blocks with a copy button, a remembered light/dark theme that follows the OS by
  default, and a branded loading screen. The JSON spec playground editor highlights its JSON as you
  type.

### Fixed

- Code samples in the README, the NuGet readme and the docs passed object values with quotes
  inside an attribute (`YAxis="new AxisSpec { Title = "Sessions" }"`), which does not compile;
  they now use `YAxis="@(new AxisSpec { Title = "Sessions" })"`.
- Performance check with large data (numbers in `docs/implementation-notes.md`):
  - Pies with many slices: outside labels are limited to what fits down each side (the largest
    slices keep theirs; all slices stay in the tooltip), and the legend and color lookups are no
    longer quadratic. 1000 slices: from about 1 s (10 000: minutes) to under 40 ms.
  - Large line and area series: the screen reader description and legend tooltips no longer copy
    every point, and x pixels are mapped only for the points drawn. A 1M-point line lays out in
    about 40 ms instead of 100 ms and allocates 0.3 MB instead of 38 MB. In the browser, zooming
    the docs site's 200k-point chart (WebAssembly) went from about 0.6 s to 0.1 s.
  - Stacked series with the same x values stack per index: three stacked 1M-point areas from
    590 ms to 120 ms.
  - CSV datasets are read straight into columns with a fast path for ISO times: 200k rows in
    about half the time and memory.
  - PNG export uses one PNG filter (Up) instead of trying all: the same file size in about half
    the encoding time.
  - Large scatter series are thinned: above the downsampling threshold, at most three markers per
    square one marker radius wide, which renders the same (translucent markers are solid by then)
    while outliers and sparse areas keep every point. 100k points in a cloud draw about 20k, with a
    fifth of the tooltip data; the trend line still uses every point. Docs: a 100 000-point scatter
    on the Large data page.
- Pie and donut labels inside slices no longer spill over the ring. The fit test now checks the
  horizontal label box against the slice, so on the sides of a thin donut a label that would run
  across the ring is placed outside with a leader line instead.
- Leader lines of outside pie labels no longer cross or run over each other when tiny slices
  crowd the top or bottom. Each runs from its slice to a bend at its label's height and then
  straight across to the text; labels keep slice order, and a bend moves outward only where the
  leader would otherwise pass over a neighbour's.

### Milestone 6

- JSON chart specs (`RioCharts.Core.Specs`): series name dataset fields (`dataset`, `x`, `y`) with
  `filter`, `timeBucket`, `aggregate`, `groupBy`, `sort` and `limit`; inline `data` for small sets;
  `"type": "auto"` picks line, bar or donut. `ChartSpecJson.Parse` is tolerant (letter case,
  unknown fields, synonyms such as column or doughnut, a single series object) and returns errors
  that name the path and the valid options; `ChartSpecJson.Schema()` gives the JSON schema with
  descriptions. `ChartSpecBinder` binds a spec to `ChartDataset`s or an `IChartDataSource`.
- Blazor: `<Chart Spec="spec" Datasets="datasets" />`; binding errors show on the chart.
- New package `RioCharts.AI`: `ChartTool` (create_chart, list_datasets, get_chart_schema) as
  Microsoft.Extensions.AI functions and MCP server tools (`WithRioChartsTools`), rendering with
  RioCharts.Skia; `ChartRazor.FromSpec` turns a spec into component markup.
- Demo: spec playground at `/spec`, the schema at `/ai/schema.json`, an MCP server at `/mcp`.
- **Breaking:** the chart's `Spec` property is now the `Spec` parameter; use `GetSpec()` to read
  the model. `SeriesSpec.Id` is optional (generated for JSON specs).

### Milestone 5

- New package `RioCharts.Skia`: `ChartExport.ToPng` and `ChartExport.ToSvg` render a `ChartSpec`
  and data on the server with SkiaSharp, using the same layout as the Blazor components and real
  font metrics (`SkiaTextMeasurer`). `ExportOptions` sets size, pixel density, theme
  (`ExportTheme.Light`/`Dark`, with per-token overrides), background, fonts and culture.
  `ChartExport.Layout` returns the layout for further use; `ToSvg`/`ToPng` also take a scene.

### Milestone 4

- Zoom and pan on the x axis: `Zoomable="true"`. Drag to zoom in, Shift+drag to pan,
  Ctrl/⌘+wheel to zoom at the pointer, double-click or "Reset zoom" to zoom out. The y axes fit
  the visible data, and downsampling runs on the visible points only.
- `@bind-VisibleRange` (`ChartRange`), `OnZoomChanging` (clamp or cancel), and
  `ZoomToAsync`, `PanAsync`, `ResetZoomAsync`, `GetVisibleRange` on the chart reference.
- Linked charts: `Group="name"` shares the crosshair (in the browser) and the zoom.
- Live data: `SeriesBuffer` (append from any thread, capacity and time window) on a series'
  `Buffer` parameter; the chart redraws at most every `RefreshInterval` ms (default 100) and keeps
  the tooltip open while it updates. `ConsumeAsync` feeds a buffer from an `IAsyncEnumerable`.
- Annotations: `<PointAnnotation>` (a marker with a label) and `<Callout>` (a text box with a
  connector line); `AnnotationType.Point` and `Callout` with `X`, `Y`, `OffsetX`, `OffsetY`.
- Draggable reference lines: `Draggable="true"`, with `@bind-Value` on `<ReferenceLine>` and
  `OnAnnotationChanged` on the chart.
- Display time zone: `TimeZone="Europe/Stockholm"` (or `"UTC"`, `"local"` for the browser's
  zone). Times are plotted on instants, so lines never double back at DST changes; ticks
  (midnights, Mondays, months) and labels use the zone, and tooltips show the offset when it
  differs from the viewer's. `UnspecifiedTimes` says how DateTime values without a zone are read.
  The default is unchanged: times are shown as given.
- Canvas series layer: `SeriesLayer="SeriesLayer.Canvas"` draws the series on a canvas (axes,
  labels and annotations stay SVG), with a higher default downsampling threshold;
  `DownsampleThreshold` on the chart sets it explicitly.
- **Breaking:** `<ReferenceLine>` is generic (`ReferenceLine<TValue>`, inferred from `Value`) so
  it can bind its value. `Axis` and `LabelPosition` moved from `AnnotationBase` to the line and
  band components.

### Milestone 3

- `<PieSeries>`, `<DonutSeries>` and `<RadialBarSeries>`. The x value names each slice and the
  legend lists slices; clicking one hides it.
- Pie labels: percentages (or values with `Format`) inside slices that fit, otherwise outside
  with leader lines, stacked per side so they never overlap. Donuts show the total in the middle.
- `StartAngle`/`EndAngle` (half donuts fit their space), `InnerRadius`, `GroupSmallSlices`
  ("Other"), and nested rings from several pie series.
- Radial bars: one track per category, `Max` for the full track, name and value at the start.
- Slice tooltips with a hover halo, and `OnPointClick` for slices and radial bars.
- **Breaking:** `SeriesSpec.DataLabels` and the series `DataLabels` parameter are now `bool?`
  (null: on for pie, donut and radial bar, off otherwise).

### Project

- Project icon (`assets/icon.svg`, `assets/icon.png`), used as the NuGet package icon and the demo favicon.

### Milestone 2

- Tooltip and crosshair, on by default: one tooltip per x across series, or per point with
  `Tooltip="new TooltipSpec { Shared = false }"`. Handled in the browser, no server round trips.
- Stacked series: `Stack="name"` on bars, areas and lines.
- Multiple Y axes: `YAxes` on the chart and `YAxisId` on series; extra axes align to the grid.
- Data labels: `DataLabels="true"` on a series, with collision avoidance.
- Annotations: `<ReferenceLine>` and `<ReferenceBand>` on either axis, or `Annotations` as data.
- Events: `OnPointClick` (with the item) and `OnAnnotationClick`.
- `Format` on series for tooltip and data label values.
- **Breaking:** `ChartLayoutResult` gains `Tooltip` and `YScales`; `YScale` is now the scale of
  the axis that owns the grid. The series layer is split into `rio-plot` and `rio-labels` groups.

### Breaking

- The single `RioCharts` package and its `<RioChart Series="...">` component are replaced by
  `RioCharts.Core` and `RioCharts.Blazor` with `<Chart>` and `<LineSeries>`, `<AreaSeries>`,
  `<BarSeries>` child components.
- Removed for now (they return in later milestones): pie, donut and funnel charts, bubble
  charts and heatmaps, multiple Y axes, tooltips, crosshair, pan and zoom.

### Added

- `RioCharts.Core`: columnar `SeriesData` (items with selectors or arrays), linear, time and band
  scales, nice and calendar-aware time ticks, compact culture-aware formatting, linear/monotone/step
  path builders with gaps, LTTB downsampling with gaps, a render-agnostic scene (static, series and
  overlay layers), a hit-test index and a serializable `ChartSpec`.
- `RioCharts.Blazor`: responsive `<Chart>` (ResizeObserver, measured font widths), SVG scene
  renderer, legend with `@bind-HiddenSeries` and `OnLegendClick`, CSS-variable theming with
  light and dark defaults.
- MIT license.
