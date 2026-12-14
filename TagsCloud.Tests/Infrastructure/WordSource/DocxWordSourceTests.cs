using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Infrastructure.WordSource;
using TagsCloud.Tests.Support;

namespace TagsCloud.Tests.Infrastructure.WordSource;

[TestFixture]
public class DocxWordSourceTests
{
    private TempDirectory temp = null!;

    [SetUp]
    public void SetUp() => temp = new TempDirectory();

    [TearDown]
    public void TearDown() => temp.Dispose();

    [Test]
    public void ReadWords_ReturnsTextOfAllParagraphsInOrder()
    {
        var path = DocxBuilder.Create(temp.PathOf("doc.docx"), "Первый абзац", "a < b & c", "Третий");

        new DocxWordSource().ReadWords(path).Should().Equal(new[] { "Первый абзац", "a < b & c", "Третий" },
            "из docx должен извлекаться текст всех абзацев по порядку, спецсимволы XML - в исходном виде");
    }

    [Test]
    public void ReadWords_ArchiveWithoutDocumentXml_ThrowsInvalidData()
    {
        var path = DocxBuilder.CreateWithoutDocument(temp.PathOf("broken.docx"));

        Action act = () => new DocxWordSource().ReadWords(path);

        act.Should().Throw<InvalidDataException>("в архиве нет word/document.xml - это не документ Word");
    }
}
