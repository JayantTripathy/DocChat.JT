using System.Text.Json;
using DocChat.Ingest;

// DocChat.JT - Part 2: read PDFs, clean them and split them into chunks that keep their page numbers.
var folder = args.Length > 0 ? args[0] : "docs";
const int MaxWords = 120;     // about 160 tokens: small enough to be precise, big enough to make sense
const int OverlapWords = 25;  // a sentence or two repeated, so an answer split across chunks isn't lost

var pdfs = Directory.GetFiles(folder, "*.pdf");
if (pdfs.Length == 0)
{
    Console.WriteLine($"No PDF files found in '{folder}'. Put your PDFs there, or pass a folder: dotnet run -- C:\\MyDocs");
    return;
}

var allChunks = new List<Chunk>();
foreach (var pdf in pdfs)
{
    var pages = PdfTextReader.ReadPages(pdf);          // 1. read, page by page
    var clean = TextCleaner.Clean(pages);              // 2. remove headers, footers, page numbers
    var chunks = TextChunker.Chunk(clean, MaxWords, OverlapWords); // 3. split into chunks

    Console.WriteLine($"{Path.GetFileName(pdf)}: {pages.Count} pages -> {chunks.Count} chunks");
    allChunks.AddRange(chunks);
}

Directory.CreateDirectory("output");
var json = JsonSerializer.Serialize(allChunks, new JsonSerializerOptions { WriteIndented = true });
await File.WriteAllTextAsync(Path.Combine("output", "chunks.json"), json);

Console.WriteLine($"\nSaved {allChunks.Count} chunks to output/chunks.json\n");

// Show the chunks that mention sick leave, with their page numbers: this is what RAG will cite.
foreach (var chunk in allChunks.Where(c => c.Text.Contains("sick", StringComparison.OrdinalIgnoreCase)))
{
    Console.WriteLine($"[{chunk.Id}] {chunk.Source}, page {chunk.Page}, {chunk.WordCount} words");
    Console.WriteLine($"  {chunk.Text[..Math.Min(140, chunk.Text.Length)]}...\n");
}
