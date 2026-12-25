using System.Text.Json;
using DocChat.Ingest;

// DocChat.JT - Part 2: read PDFs, clean them and split them into chunks that keep their page numbers.
var folder = FindFolder(args.Length > 0 ? args[0] : "docs");
const int MaxWords = 120;     // about 160 tokens: small enough to be precise, big enough to make sense
const int OverlapWords = 25;  // a sentence or two repeated, so an answer split across chunks isn't lost

if (folder is null)
{
    Console.WriteLine("Folder not found. Put your PDFs in a 'docs' folder next to Program.cs, or pass a folder: dotnet run -- C:\\MyDocs");
    return;
}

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

// Save next to the docs folder (the project folder), not in bin\Debug.
var outputFolder = Path.Combine(Path.GetDirectoryName(folder)!, "output");
Directory.CreateDirectory(outputFolder);
var json = JsonSerializer.Serialize(allChunks, new JsonSerializerOptions { WriteIndented = true });
await File.WriteAllTextAsync(Path.Combine(outputFolder, "chunks.json"), json);

Console.WriteLine($"\nSaved {allChunks.Count} chunks to output/chunks.json\n");

// Show the chunks that mention sick leave, with their page numbers: this is what RAG will cite.
foreach (var chunk in allChunks.Where(c => c.Text.Contains("sick", StringComparison.OrdinalIgnoreCase)))
{
    Console.WriteLine($"[{chunk.Id}] {chunk.Source}, page {chunk.Page}, {chunk.WordCount} words");
    Console.WriteLine($"  {chunk.Text[..Math.Min(140, chunk.Text.Length)]}...\n");
}

// Visual Studio runs the app from bin\Debug\net11.0, so look for the folder there and in the folders above it.
static string? FindFolder(string name)
{
    if (Path.IsPathRooted(name))
        return Directory.Exists(name) ? Path.GetFullPath(name) : null;

    foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
    {
        for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, name);
            if (Directory.Exists(candidate))
                return Path.GetFullPath(candidate);
        }
    }
    return null;
}
