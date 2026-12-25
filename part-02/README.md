# Part 02: Read and chunk your PDFs in .NET

A .NET console app that turns PDFs into **chunks**: small pieces of text that each remember their **source file and page number**. In Part 03 we turn these chunks into embeddings and search them.

Blog post: https://jayanttripathy.com/read-chunk-pdf-dotnet-rag/

## What it does

1. **Reads** each PDF page by page with [PdfPig](https://github.com/UglyToad/PdfPig) (`PdfTextReader.cs`)
2. **Cleans** the text: removes repeated headers and footers, page numbers and broken line breaks (`TextCleaner.cs`)
3. **Chunks** each page into pieces of whole sentences, about 120 words each, with a 25-word overlap (`TextChunker.cs`)
4. **Saves** everything to `output/chunks.json`

## Run it

Needs the .NET 11 SDK (`dotnet --version`). It also builds on .NET 10 if you change `net11.0` to `net10.0` in the `.csproj`.

```bash
cd part-02
dotnet run
```

Use your own PDFs:

```bash
dotnet run -- C:\MyDocs
```

The sample PDFs in `docs/` (a leave policy and an expense policy) are for a **fictional** company, Northwind Labs.

## Files

| File | What it is |
|---|---|
| `Program.cs` | Reads every PDF in the folder, runs the 3 steps, saves `chunks.json` |
| `PdfTextReader.cs` | PdfPig: text per page, in reading order |
| `TextCleaner.cs` | Removes headers, footers, page numbers, hyphenated line breaks |
| `TextChunker.cs` | Sentence-based chunks with overlap; a chunk never crosses a page |
| `docs/` | Two fictional sample PDFs |

Scanned PDFs (pictures of pages) have no text layer, so PdfPig reads nothing from them. We'll cover OCR later.
