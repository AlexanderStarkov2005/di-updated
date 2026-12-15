using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Presentation.Console;

namespace TagsCloud.Tests.Presentation;

[TestFixture]
public class CommandLineOptionsTests
{
    private static int Html(string value) => ColorTranslator.FromHtml(value).ToArgb();

    [Test]
    public void Parse_NoArguments_ReturnsDefaults()
    {
        var options = CommandLineOptions.Parse(Array.Empty<string>());

        options.InputPath.Should().Be("words.txt", "входной файл по умолчанию - words.txt");
        options.OutputPath.Should().Be("cloud.png", "выходной файл по умолчанию - cloud.png");
        options.Algorithm.Should().Be("circular", "алгоритм по умолчанию - circular");
        options.ImageFormatExtension.Should().Be(".png", "формат по умолчанию - png");
        options.ImageSize.Should().Be(new Size(1200, 800), "размер по умолчанию - 1200×800");
        options.MinFontSize.Should().Be(12, "минимальный кегль по умолчанию - 12");
        options.MaxFontSize.Should().Be(64, "максимальный кегль по умолчанию - 64");
        options.Palette.Should().HaveCount(4, "палитра по умолчанию состоит из четырёх цветов");
    }

    [Test]
    public void Parse_AppliesArguments_RegardlessOfDashesAndNameCase()
    {
        var options = CommandLineOptions.Parse(new[]
        {
            "--input=in.docx", "-output=out/result.jpg", "ALGORITHM=grid", "--format=.jpg",
            "--size=800x600", "--font=Consolas", "--min-font=8", "--max-font=40",
            "--background=#101010", "--colors=#FF0000 , ,Blue", "--unknown=1", "--verbose"
        });

        options.InputPath.Should().Be("in.docx");
        options.OutputPath.Should().Be("out/result.jpg", "дефисы в начале имени необязательны");
        options.Algorithm.Should().Be("grid", "имена аргументов не зависят от регистра");
        options.ImageFormatExtension.Should().Be(".jpg");
        options.ImageSize.Should().Be(new Size(800, 600));
        options.FontFamily.Should().Be("Consolas");
        options.MinFontSize.Should().Be(8);
        options.MaxFontSize.Should().Be(40);
        options.BackgroundColor.ToArgb().Should().Be(Html("#101010"));
        options.Palette.Select(c => c.ToArgb()).Should().Equal(new[] { Html("#FF0000"), Color.Blue.ToArgb() },
            "пустые элементы палитры отбрасываются, пробелы обрезаются, неизвестные аргументы игнорируются");
    }

    [TestCase("--size=axb")]
    [TestCase("--size=0x600")]
    [TestCase("--min-font=abc")]
    [TestCase("--colors=,")]
    public void Parse_InvalidValue_Throws(string argument)
    {
        Action act = () => CommandLineOptions.Parse(new[] { argument });

        act.Should().Throw<ArgumentException>($"значение в «{argument}» некорректно, и об этом нужно сообщить пользователю");
    }

    [Test]
    public void Parse_MinFontGreaterThanMax_Throws()
    {
        Action act = () => CommandLineOptions.Parse(new[] { "--min-font=50", "--max-font=10" });

        act.Should().Throw<ArgumentException>("минимальный кегль не может быть больше максимального")
            .WithMessage("*--min-font*");
    }
}
