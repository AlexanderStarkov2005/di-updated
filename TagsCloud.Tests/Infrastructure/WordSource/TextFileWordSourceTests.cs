using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Infrastructure.WordSource;
using TagsCloud.Tests.Support;

namespace TagsCloud.Tests.Infrastructure.WordSource;

[TestFixture]
public class TextFileWordSourceTests
{
    [Test]
    public void ReadWords_ReturnsFileLines_ForAnyLineEndings()
    {
        using var temp = new TempDirectory();
        var path = temp.WriteText("words.txt", "первая строка\r\nвторая\n\nчетвёртая");

        var lines = new TextFileWordSource().ReadWords(path);

        lines.Should().Equal(new[] { "первая строка", "вторая", "", "четвёртая" },
            "из txt-файла должны читаться строки как есть (в UTF-8, с любыми переводами строк)");
    }
}
