using System.Text.RegularExpressions;

namespace DocChat.Ingest;

/// <summary>Step 2: remove noise that would end up in every chunk (headers, footers, page numbers).</summary>
public static partial class TextCleaner
{
    public static List<PageText> Clean(List<PageText> pages)
    {
        // A line that appears on most pages (a footer such as "Company - Policy") is noise.
        // Needs at least 2 pages to tell; a one-page document keeps all its lines.
        var repeated = pages
            .SelectMany(p => Lines(p.Text).Distinct())
            .GroupBy(line => line)
            .Where(g => pages.Count >= 2 && g.Count() >= Math.Max(2, pages.Count * 0.6))
            .Select(g => g.Key)
            .ToHashSet();

        return pages.Select(p => p with { Text = CleanPage(p.Text, repeated) }).ToList();
    }

    static string CleanPage(string text, HashSet<string> repeated)
    {
        var kept = Lines(text)
            .Where(line => !repeated.Contains(line))
            .Where(line => !PageNumberLine().IsMatch(line));   // "Page 3", "3", "- 3 -", "3 of 5"

        var joined = string.Join("\n", kept);
        joined = HyphenatedLineBreak().Replace(joined, "$1$2");   // "appoint-\nment" -> "appointment"
        joined = SingleLineBreak().Replace(joined, " ");          // lines inside a paragraph -> spaces
        joined = ManySpaces().Replace(joined, " ");
        return joined.Trim();
    }

    static IEnumerable<string> Lines(string text) =>
        text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0);

    [GeneratedRegex(@"^(page\s*)?-?\s*\d+\s*-?(\s*(of|/)\s*\d+)?$", RegexOptions.IgnoreCase)]
    private static partial Regex PageNumberLine();

    [GeneratedRegex(@"(\w)-\n(\w)")]
    private static partial Regex HyphenatedLineBreak();

    [GeneratedRegex(@"(?<!\n)\n(?!\n)")]
    private static partial Regex SingleLineBreak();

    [GeneratedRegex(@"[ \t]{2,}")]
    private static partial Regex ManySpaces();
}
