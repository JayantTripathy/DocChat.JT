using System.Text.RegularExpressions;

namespace DocChat.Ingest;

/// <summary>One searchable piece of a document. Page lets us cite the source later ("leave-policy.pdf, page 3").</summary>
public record Chunk(string Id, string Source, int Page, int WordCount, string Text);

/// <summary>Step 3: split each page into chunks of whole sentences, with a small overlap between chunks.</summary>
public static partial class TextChunker
{
    public static List<Chunk> Chunk(List<PageText> pages, int maxWords = 120, int overlapWords = 25)
    {
        var chunks = new List<Chunk>();

        // A chunk never crosses a page boundary, so every chunk has exactly one page to cite.
        foreach (var page in pages)
        {
            var sentences = SentenceEnd().Split(page.Text)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .ToList();

            var current = new List<string>();
            int words = 0;

            foreach (var sentence in sentences)
            {
                int sentenceWords = CountWords(sentence);

                // Full? Save the chunk, then start the next one with its last sentences (the overlap).
                if (words + sentenceWords > maxWords && current.Count > 0)
                {
                    chunks.Add(Build(page, chunks.Count + 1, current));
                    current = Overlap(current, overlapWords);
                    words = current.Sum(CountWords);
                }
                current.Add(sentence);
                words += sentenceWords;
            }
            if (current.Count > 0)
                chunks.Add(Build(page, chunks.Count + 1, current));
        }
        return chunks;
    }

    // Whole sentences from the end of the chunk, up to overlapWords words (never the whole chunk).
    static List<string> Overlap(List<string> chunk, int overlapWords)
    {
        var tail = new List<string>();
        int count = 0;
        for (int i = chunk.Count - 1; i > 0 && count + CountWords(chunk[i]) <= overlapWords; i--)
        {
            tail.Insert(0, chunk[i]);
            count += CountWords(chunk[i]);
        }
        return tail;
    }

    static Chunk Build(PageText page, int number, List<string> sentences)
    {
        var text = string.Join(" ", sentences);
        return new Chunk($"{page.Source}#{number}", page.Source, page.PageNumber, CountWords(text), text);
    }

    static int CountWords(string text) =>
        text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    // A sentence ends with . ! or ? followed by whitespace.
    [GeneratedRegex(@"(?<=[.!?])\s+")]
    private static partial Regex SentenceEnd();
}
