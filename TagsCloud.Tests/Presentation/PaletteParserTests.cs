using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Presentation.Gui;

namespace TagsCloud.Tests.Presentation;

[TestFixture]
public class PaletteParserTests
{
    [Test]
    public void Parse_AcceptsHexAndNames_SeparatedByCommaOrSemicolon()
    {
        var colors = PaletteParser.Parse("Red; #0000FF ,,Green");

        colors.Select(c => c.ToArgb()).Should().Equal(
            new[] { Color.Red.ToArgb(), ColorTranslator.FromHtml("#0000FF").ToArgb(), Color.Green.ToArgb() },
            "палитра принимает и имена цветов, и #RRGGBB, разделители — запятая и точка с запятой, пустые элементы пропускаются");
    }

    [TestCase("")]
    [TestCase(" , ; ")]
    [TestCase("Red, Blorple")]
    public void Parse_EmptyPaletteOrUnknownColor_Throws(string text)
    {
        Action act = () => PaletteParser.Parse(text);

        act.Should().Throw<InvalidOperationException>($"палитра «{text}» пуста или содержит неизвестный цвет");
    }
}
