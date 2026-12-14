using System.IO.Compression;
using System.Xml.Linq;

namespace TagsCloud.Tests.Support;

public static class DocxBuilder
{
    private static readonly XNamespace W = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    public static string Create(string path, params string[] paragraphs)
    {
        var document = new XDocument(
            new XElement(W + "document",
                new XElement(W + "body",
                    paragraphs.Select(text =>
                        new XElement(W + "p",
                            new XElement(W + "r",
                                new XElement(W + "t", text)))))));

        using var file = File.Create(path);
        using var archive = new ZipArchive(file, ZipArchiveMode.Create);
        var entry = archive.CreateEntry("word/document.xml");
        using var stream = entry.Open();
        document.Save(stream);
        return path;
    }

    public static string CreateWithoutDocument(string path)
    {
        using var file = File.Create(path);
        using var archive = new ZipArchive(file, ZipArchiveMode.Create);
        var entry = archive.CreateEntry("something/else.xml");
        using var writer = new StreamWriter(entry.Open());
        writer.Write("<root/>");
        return path;
    }
}
