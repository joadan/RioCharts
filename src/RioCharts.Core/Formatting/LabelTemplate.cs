using System.Text;

namespace RioCharts.Core.Formatting;

/// <summary>
/// The texts a data label template (<see cref="SeriesOptions.DataLabelFormat"/>) can use, already formatted. Null means the
/// chart type has no such value, so the placeholder is written as is.
/// </summary>
internal readonly record struct LabelValues(
    string Value,
    string? Name = null,
    string? Series = null,
    string? Share = null,
    string? OfPrevious = null,
    string? OfFirst = null,
    string? Target = null);

/// <summary>
/// Fills a data label template such as "{value} users ({ofFirst})": each <c>{name}</c> is replaced by that value's text
/// (names ignore case), <c>{{</c> and <c>}}</c> write a brace, and anything else is kept as written.
/// </summary>
internal static class LabelTemplate
{
    /// <summary>The placeholders a template may use, in the order the docs list them.</summary>
    public static readonly string[] Names = ["value", "name", "series", "share", "ofPrevious", "ofFirst", "target"];

    /// <summary>
    /// The template with its placeholders filled in. <paramref name="unknown"/> is the first placeholder that is not known
    /// or has no value for this chart type (it stays in the text as written), else null.
    /// </summary>
    public static string Fill(string template, in LabelValues values, out string? unknown)
    {
        unknown = null;
        if (template.IndexOfAny(['{', '}']) < 0)
        {
            return template;
        }

        var sb = new StringBuilder(template.Length + 16);
        for (var i = 0; i < template.Length; i++)
        {
            var c = template[i];
            if ((c == '{' || c == '}') && i + 1 < template.Length && template[i + 1] == c)
            {
                sb.Append(c);
                i++;
                continue;
            }

            var end = c == '{' ? template.IndexOf('}', i + 1) : -1;
            if (end < 0)
            {
                sb.Append(c);
                continue;
            }

            var name = template.AsSpan(i + 1, end - i - 1).Trim();
            if (Lookup(name, values) is { } text)
            {
                sb.Append(text);
            }
            else
            {
                unknown ??= name.ToString();
                sb.Append(template, i, end - i + 1);
            }

            i = end;
        }

        return sb.ToString();
    }

    private static string? Lookup(ReadOnlySpan<char> name, in LabelValues v) =>
        name.Equals("value", StringComparison.OrdinalIgnoreCase) ? v.Value
        : name.Equals("name", StringComparison.OrdinalIgnoreCase) ? v.Name
        : name.Equals("series", StringComparison.OrdinalIgnoreCase) ? v.Series
        : name.Equals("share", StringComparison.OrdinalIgnoreCase) ? v.Share
        : name.Equals("ofPrevious", StringComparison.OrdinalIgnoreCase) ? v.OfPrevious
        : name.Equals("ofFirst", StringComparison.OrdinalIgnoreCase) ? v.OfFirst
        : name.Equals("target", StringComparison.OrdinalIgnoreCase) ? v.Target
        : null;
}
