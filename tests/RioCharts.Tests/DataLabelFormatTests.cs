using System.Globalization;
using RioCharts.AI;
using RioCharts.Core;
using RioCharts.Core.Data;
using RioCharts.Core.Definitions;
using RioCharts.Core.Formatting;
using RioCharts.Core.Layout;
using RioCharts.Core.Scene;
using RioCharts.Skia;

namespace RioCharts.Tests;

/// <summary><see cref="SeriesOptions.DataLabelFormat"/>: data label text with placeholders.</summary>
public class DataLabelFormatTests
{
    private static readonly LayoutOptions Options = new() { Width = 640, Height = 360, Culture = CultureInfo.InvariantCulture };

    private static IEnumerable<Node> All(Node node) => node is GroupNode g ? g.Children.SelectMany(All).Prepend(g) : [node];

    private static List<string> Texts(ChartLayoutResult layout) =>
        [.. All(layout.Scene.Series).Concat(All(layout.Scene.Static)).OfType<TextNode>().Select(t => t.Text)];

    private static ChartLayoutResult Layout(SeriesOptions series, SeriesData data, LayoutOptions? options = null) =>
        ChartLayout.Compute(new ChartDefinition { Series = [series] }, new Dictionary<string, SeriesData> { [series.Id] = data }, options ?? Options);

    // ---------- The template ----------

    [Theory]
    [InlineData("{value} users", "1,200 users")]
    [InlineData("{name}: {VALUE}", "Visits: 1,200")]
    [InlineData("{ value } ({share})", "1,200 (40%)")]
    [InlineData("{{value}} is {value}", "{value} is 1,200")]
    [InlineData("no placeholders", "no placeholders")]
    [InlineData("open { brace", "open { brace")]
    [InlineData("", "")]
    public void Placeholders_are_filled_and_double_braces_write_one(string template, string expected)
    {
        var text = LabelTemplate.Fill(template, new LabelValues("1,200", Name: "Visits", Share: "40%"), out var unknown);

        Assert.Equal(expected, text);
        Assert.Null(unknown);
    }

    [Fact]
    public void An_unknown_placeholder_or_one_the_chart_has_not_is_kept_as_written()
    {
        Assert.Equal("1 {total} {target}", LabelTemplate.Fill("{value} {total} {target}", new LabelValues("1"), out var unknown));
        Assert.Equal("total", unknown);
    }

    // ---------- Every chart type with data labels uses it ----------

    public static TheoryData<string> LabelledCases()
    {
        var data = new TheoryData<string>();
        foreach (var (name, c) in SnapshotTests.Cases)
        {
            // The gauge's value is the chart's, not a point's; maps have no data labels.
            if (c.Spec.Series.Count > 0 && c.Spec.Series.All(s => s.Type is not (SeriesType.Gauge or SeriesType.Map)) && Labelled(c, true) != Labelled(c, false))
            {
                data.Add(name);
            }
        }

        return data;
    }

    private static string Labelled(SnapshotTests.Case c, bool labels, string? format = null) =>
        SvgExporter.Write(LayoutOf(c, labels, format).Scene, ExportTheme.Light, "sans-serif", "#ffffff");

    private static ChartLayoutResult LayoutOf(SnapshotTests.Case c, bool labels, string? format = null) =>
        ChartLayout.Compute(c.Spec with { Series = [.. c.Spec.Series.Select(s => s with { DataLabels = labels, DataLabelFormat = format })] }, c.Data,
            new LayoutOptions { Width = c.Width * 3, Height = c.Height * 3, Culture = CultureInfo.GetCultureInfo(c.Culture), XRange = c.XRange });

    [Theory]
    [MemberData(nameof(LabelledCases))]
    public void Every_chart_type_with_data_labels_writes_the_template(string name)
    {
        var c = SnapshotTests.Cases[name];

        var layout = LayoutOf(c, true, "‹{value}›");

        Assert.Contains(Texts(layout), t => t.StartsWith('‹') && t.EndsWith('›') && t.Length > 2);
        Assert.DoesNotContain(layout.Warnings, w => w.Contains("dataLabelFormat", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(LabelledCases))]
    public void Every_chart_type_with_data_labels_writes_each_points_own_text(string name)
    {
        var c = SnapshotTests.Cases[name];
        var own = c with { Data = c.Data.ToDictionary(d => d.Key, d => d.Value.WithLabels([.. Enumerable.Repeat("«{value}»", d.Value.Count)])) };

        var layout = LayoutOf(own, true, "‹{value}›"); // the point's own text wins over the series' template

        // (An "Other" slice or a treemap group has no item of its own, so it keeps the series' template.)
        Assert.Contains(Texts(layout), t => t.StartsWith('«') && t.EndsWith('»') && t.Length > 2);
    }

    [Fact]
    public void A_points_own_text_stays_with_it_when_the_stages_are_sorted()
    {
        var data = SeriesData.FromCategories(["Cart", "Visits", "Views"], [7000.0, 15000, 10000]).WithLabels(["cart", null, "views"]);

        var layout = Layout(new SeriesOptions { Id = "f", Type = SeriesType.Funnel, Sort = ChartSort.Descending }, data, Options with { Width = 900, Height = 400 });

        Assert.Equal(["15,000 (100%)", "views", "cart"], Texts(layout).Where(t => t.Contains('%') || t is "views" or "cart"));
    }

    // ---------- Chart types' own placeholders ----------

    private static readonly SeriesData Shop = SeriesData.FromCategories(["Visits", "Views", "Cart", "Paid"], [15000.0, 10000, 7000, 4000]);

    [Fact]
    public void A_funnel_can_show_the_share_of_the_first_stage()
    {
        var layout = Layout(new SeriesOptions { Id = "f", Type = SeriesType.Funnel, DataLabelFormat = "{value} ({ofFirst})" }, Shop,
            Options with { Width = 900, Height = 400 });

        Assert.Contains("15,000 (100%)", Texts(layout));
        Assert.Contains("10,000 (66.7%)", Texts(layout));
        Assert.Contains("7,000 (46.7%)", Texts(layout)); // of Visits, not 70% of Views
        Assert.Contains("4,000 (26.7%)", Texts(layout));
    }

    [Fact]
    public void A_pie_can_name_its_slices()
    {
        var layout = Layout(new SeriesOptions { Id = "p", Type = SeriesType.Pie, DataLabelFormat = "{name}: {share}" },
            SeriesData.FromCategories(["Yes", "No"], [3.0, 1]));

        Assert.Contains("Yes: 75%", Texts(layout));
        Assert.Contains("No: 25%", Texts(layout));
    }

    [Fact]
    public void A_bullet_can_show_its_target()
    {
        var layout = Layout(new SeriesOptions { Id = "b", Type = SeriesType.Bullet, Max = 300, DataLabels = true, DataLabelFormat = "{value} of {target}" },
            SeriesData.FromCategories(["North"], [182.0]).WithTargets([160.0]));

        Assert.Contains("182 of 160", Texts(layout));
    }

    [Fact]
    public void Bars_can_add_words_and_their_category()
    {
        var layout = Layout(new SeriesOptions { Id = "s", Name = "Sales", Type = SeriesType.Bar, DataLabels = true, DataLabelFormat = "{name} {series}: {value} k" },
            SeriesData.FromCategories(["Q1", "Q2"], [12.0, 15]));

        Assert.Contains("Q1 Sales: 12 k", Texts(layout));
        Assert.Contains("Q2 Sales: 15 k", Texts(layout));
    }

    [Fact]
    public void An_empty_text_hides_the_label()
    {
        var bars = new SeriesOptions { Id = "s", Type = SeriesType.Bar, DataLabels = true };
        var data = SeriesData.FromCategories(["Q1", "Q2"], [12.0, 15]);

        Assert.Contains("12", Texts(Layout(bars, data)));
        Assert.DoesNotContain("12", Texts(Layout(bars with { DataLabelFormat = " " }, data)));
        Assert.DoesNotContain(Texts(Layout(new SeriesOptions { Id = "f", Type = SeriesType.Funnel, DataLabelFormat = "" }, Shop)), t => t.Contains('%'));
    }

    [Fact]
    public void A_placeholder_the_chart_type_has_not_warns_once()
    {
        var layout = Layout(new SeriesOptions { Id = "s", Type = SeriesType.Bar, DataLabels = true, DataLabelFormat = "{value} ({share})" },
            SeriesData.FromCategories(["Q1", "Q2"], [12.0, 15]));

        Assert.Contains("12 ({share})", Texts(layout));
        Assert.Single(layout.Warnings, w => w.Contains("dataLabelFormat uses {share}", StringComparison.Ordinal));
    }

    [Fact]
    public void Without_a_template_labels_are_unchanged()
    {
        var funnel = new SeriesOptions { Id = "f", Type = SeriesType.Funnel };

        Assert.Equal(Texts(Layout(funnel, Shop)), Texts(Layout(funnel with { DataLabelFormat = null }, Shop)));
        Assert.Contains("10,000 (66.7%)", Texts(Layout(funnel, Shop, Options with { Width = 900, Height = 400 })));
    }

    // ---------- Definitions and Razor ----------

    [Fact]
    public void Definitions_read_and_write_it_and_Razor_sets_the_parameter()
    {
        var parsed = ChartDefinitionJson.Parse("""{ "series": [ { "type": "funnel", "x": "stage", "y": "users", "dataLabelFormat": "{value} ({ofFirst})" } ] }""");

        Assert.Equal("{value} ({ofFirst})", parsed.Definition!.Series.Single().DataLabelFormat);
        Assert.Contains("\"dataLabelFormat\": \"{value} ({ofFirst})\"", ChartDefinitionJson.Serialize(parsed.Definition), StringComparison.Ordinal);
        Assert.Contains(" DataLabelFormat=\"{value} ({ofFirst})\"", ChartRazor.FromDefinition(parsed.Definition, "Stage", "stages"), StringComparison.Ordinal);
    }
}
