using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace DocChat.Ingest;

/// <summary>The text of one PDF page, with its page number (starts at 1).</summary>
public record PageText(string Source, int PageNumber, string Text);

/// <summary>Step 1: read a PDF page by page, so every piece of text keeps its page number.</summary>
public static class PdfTextReader
{
    public static List<PageText> ReadPages(string path)
    {
        var source = Path.GetFileName(path);
        var pages = new List<PageText>();

        using var document = PdfDocument.Open(path);
        foreach (var page in document.GetPages())
        {
            // ContentOrderTextExtractor keeps the reading order and the line breaks,
            // which page.Text does not.
            var text = ContentOrderTextExtractor.GetText(page);
            pages.Add(new PageText(source, page.Number, text));
        }
        return pages;
    }
}
