using System.IO.Compression;
using System.Xml.Linq;
using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.WordSource;

/// <summary>Извлекает текст параграфов из документа Word OpenXML.</summary>
public sealed class DocxWordSource : IWordSource
{
    public IEnumerable<string> ReadWords(string path)
    {
        using var archive = ZipFile.OpenRead(path);
        var entry = archive.GetEntry("word/document.xml") ?? throw new InvalidDataException("В файле не найден документ Word.");
        using var stream = entry.Open();
        var document = XDocument.Load(stream);
        return document.Descendants().Where(node => node.Name.LocalName == "t").Select(node => node.Value).ToArray();
    }
}
