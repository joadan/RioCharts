# Plan: your own data label text

Status: built (Part 1 `DataLabelFormat`, Part 2 `DataLabelValue`); see implementation notes, "Data label text".

## The problem

Every chart type that writes values on the chart decides the text itself. `Format` changes how
the number is written ("C0" → "$15,000") and `DataLabels` turns labels on or off, but nobody can:

- leave out the built-in extra (a funnel's "(66.7%)", a pie slice's share),
- show a different number (a funnel's share of the first stage, not the one before),
- add words ("15,000 users"), or
- write a label from the item itself ("Paid · 4,000 · goal met").

`TooltipValue` already does this for the tooltip, so the gap is only in labels.

## Where labels are made today

All in Core, during layout, from the formatted value:

| Chart types | Code | Text today |
|---|---|---|
| Bar, column, histogram, waterfall, line, area, scatter, dumbbell (points) | `SeriesTypes.cs` adds `LabelAnchor`s; `BuildDataLabels` in `ChartLayout.Annotations.cs` writes the text | value |
| Horizontal bars | `ChartLayout.Horizontal.cs` (two places) | value |
| Pie, donut, radial bar | `ChartLayout.Polar.cs` | value (share), share uses `PercentFormat` |
| Funnel | `ChartLayout.Funnel.cs` | value (share of the stage before) |
| Treemap | `ChartLayout.Treemap.cs` | name and value |
| Heatmap, calendar heatmap | `ChartLayout.Heatmap.cs`, `ChartLayout.Calendar.cs` | value |
| Bullet | `ChartLayout.Bullet.cs` | value |
| Range bar | `ChartLayout.RangeBar.cs` | duration |
| Gauge | `ChartLayout.Gauge.cs` | value (a chart setting, not per point) |

Each layout measures the text to decide where it goes (inside, beside, or left out), so the text
has to exist **before** layout, not after it like tooltip text.

## Proposal: two parts

### Part 1: a label template in the series options (Core, JSON too)

`DataLabelFormat` on `SeriesOptions` (`dataLabelFormat` in JSON definitions, `DataLabelFormat` on
every series component): a text with placeholders that the layout fills in where it now builds the
text.

```razor
<FunnelSeries ... DataLabelFormat="{value} users ({ofFirst})" />
<PieSeries ... DataLabelFormat="{name}: {share}" />
<BarSeries ... DataLabelFormat="{value} ms" />
```

Placeholders (names to settle; each chart type documents the ones it has):

| Placeholder | Meaning | Chart types |
|---|---|---|
| `{value}` | the value, with `Format` | all |
| `{name}` | the point's x text (category, stage, slice, cell) | all |
| `{series}` | the series name | all |
| `{share}` | share of the whole, with `PercentFormat` | pie, donut, treemap, stacked bars (share of the stack: later) |
| `{ofPrevious}`, `{ofFirst}` | share of the stage before / the first | funnel |
| `{target}` | the target | bullet |

Why first:

- It covers most of what people ask for (drop the share, swap the share, add words).
- It works in JSON definitions, MCP and the AI tool, so it goes through `definition-format.md`, the
  schema and `DefinitionContractTests`, unlike a function.
- It runs inside the layout with numbers only the layout knows (shares after `Aggregate` and
  `Sort`), so there's nothing to pass from Blazor.
- Text stays measured, so placement (inside, beside, left out) keeps working.

Details:

- One small formatter in Core (`Formatting/LabelTemplate.cs`): parses once per layout, fills per
  point. `{{` and `}}` for literal braces. An unknown placeholder is written as is, plus a
  warning (English, for developers).
- An empty result means no label for that point.
- The template is user text: never translated, written in the chart's culture through the
  placeholders' own formats.
- Each layout above swaps its hard-coded text for "template or the built-in text", one helper call
  each. The built-in texts stay exactly as they are when no template is set, so no snapshot
  changes.

### Part 2: a function per item (Blazor only)

`DataLabelValue` on `SeriesBase`, like `ColorValue`:

```razor
<FunnelSeries ... DataLabelValue='s => s.Users >= s.Goal ? "goal met" : null' />
```

- `Func<TItem, string?>`; null keeps the template or built-in text. Aggregated points use their
  first item (as `ColorValue` does), or get the group: decide when building it.
- Runs once per data change into a new per-point column on `SeriesData` (`Labels`, beside
  `Colors`, set with `WithLabels`), never per render (AGENTS.md, Conventions).
- The function's text may hold the Part 1 placeholders, so `s => $"{s.Region}: {{value}}"`
  can mix item fields with the layout's numbers. That keeps the function's input simple (the item)
  while the layout still supplies shares.
- Not in JSON definitions (a function can't be saved); `ChartRazor` leaves it out.

## Order of work

1. Part 1 in Core: `LabelTemplate`, `SeriesOptions.DataLabelFormat`, the layouts in the table,
   tests per chart type (template used, empty result hides the label, unknown placeholder warns,
   no template = today's text).
2. JSON: `dataLabelFormat` in `ChartDefinitionJson` (schema, source-generated context),
   `definition-format.md`, `DefinitionContractTests`, `ChartRazor`.
3. Blazor: `DataLabelFormat` parameter on `SeriesBase`; `PublicAPI.Unshipped.txt`; guide
   (`docs/llms/guide.md`) and an example in `tests/RioCharts.Blazor.Tests/Guide/`; accept the
   regenerated `llms-full.txt`.
4. Docs site: a "Label text" section (on the data labels page or each chart page) with a live
   example; regenerate `DocsIndex`/`DocsReference`.
5. Part 2: `DataLabelValue`, `SeriesData.Labels`, bUnit test that it runs once per data change.
6. CHANGELOG (Added), implementation notes.

Parts 1 and 2 can ship as separate PRs; Part 1 alone is useful.

## Open questions

- Placeholder names: `{value}`/`{share}` (short) or match the tooltip's words ("Of first stage")?
- Should the funnel's default stay "value (share of the stage before)", or should a template-free
  option `FunnelShare = First | Previous` exist too? With a template it isn't needed.
- Stacked bars: add `{share}` of the stack now, or later?
- Should the screen reader description use the custom text too? Part 1 leaves it as it was (the
  built-in "name value" form on every chart); revisit with Part 2.
- Line/area/scatter labels: today a crowded label is dropped when it overlaps. Longer custom
  texts will drop more often; that's acceptable, but worth saying in the docs.
