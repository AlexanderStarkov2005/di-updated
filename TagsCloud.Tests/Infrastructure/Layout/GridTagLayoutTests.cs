using System.Drawing;
using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;
using TagsCloud.Infrastructure.Layout;
using TagsCloud.Tests.Support;

namespace TagsCloud.Tests.Infrastructure.Layout;

[TestFixture]
public class GridTagLayoutTests
{
    private IColorPicker picker = null!;

    [SetUp]
    public void SetUp()
    {
        picker = A.Fake<IColorPicker>();
        A.CallTo(() => picker.Pick(A<int>._, A<CloudSettings>._))
            .ReturnsLazily((int index, CloudSettings _) => Color.FromArgb(255, index, 0, 0));
    }

    private static ITextMeasurer MeasurerWithSizes(IReadOnlyDictionary<string, Size> sizeByText) =>
        TextMeasurerFake.Create(measure: (text, _) => sizeByText[text]);

    [Test]
    public void Arrange_WordsFitInRow_AreLaidOutLeftToRightInFrequencyOrder()
    {
        var measurer = MeasurerWithSizes(new Dictionary<string, Size>
        {
            ["a"] = new(100, 20), ["b"] = new(150, 30), ["c"] = new(200, 25)
        });
        var layout = new GridTagLayout(picker, measurer);
        var settings = TestSettings.Create(width: 1000, minFont: 12, maxFont: 64);
        var tags = new[] { new Tag("c", 1), new Tag("a", 3), new Tag("b", 2) };

        var result = layout.Arrange(tags, settings);

        result.Select(p => p.Tag.Text).Should().Equal(new[] { "a", "b", "c" }, "самые частые слова должны идти первыми");
        result.Select(p => p.Bounds).Should().Equal(
            new[] { new Rectangle(0, 0, 100, 20), new Rectangle(100, 0, 150, 30), new Rectangle(250, 0, 200, 25) },
            "слова, которые помещаются по ширине (100+150+200 < 1000), должны стоять в одной строке вплотную друг к другу слева направо");
        result.Select(p => p.FontSize).Should().Equal(new[] { 30, 20, 10 }, "кегль должен быть взят у измерителя текста");
        result.Select(p => (int)p.Color.R).Should().Equal(new[] { 0, 1, 2 }, "цвет должен запрашиваться по порядковому индексу тега");
        A.CallTo(() => measurer.GetFontSize(3, 1, 3, 64, 12)).MustHaveHappened();

    }

    [Test]
    public void Arrange_WordDoesNotFitInRow_WrapsToNextRowBelowTheTallestWordOfPreviousRow()
    {
        var measurer = MeasurerWithSizes(new Dictionary<string, Size>
        {
            ["a"] = new(100, 20), ["b"] = new(100, 40), ["c"] = new(100, 30)
        });
        var layout = new GridTagLayout(picker, measurer);
        var settings = TestSettings.Create(width: 250);
        var tags = new[] { new Tag("a", 3), new Tag("b", 2), new Tag("c", 1) };

        var result = layout.Arrange(tags, settings);

        result.Select(p => p.Bounds).Should().Equal(
            new[] { new Rectangle(0, 0, 100, 20), new Rectangle(100, 0, 100, 40), new Rectangle(0, 40, 100, 30) },
            "слово «c» не влезает в строку (200 + 100 > 250), поэтому должно перейти на новую строку, " +
            "начинающуюся ниже самого высокого слова первой строки (y = 40)");
    }

    [Test]
    public void Arrange_BigWords_NeverOverlap_EvenIfSomeAreWiderThanImage()
    {
        var measurer = TextMeasurerFake.Create(measure: (text, _) => new Size(text.Length * 100, 10 + text.Length * 5));
        var layout = new GridTagLayout(picker, measurer);
        var settings = TestSettings.Create(width: 1000);
        var tags = Enumerable.Range(1, 15).Select(length => new Tag(new string('x', length), length)).ToArray();

        var result = layout.Arrange(tags, settings);

        result.Should().HaveCount(15, "каждый тег должен получить своё место в сетке");
        FindIntersection(result.Select(p => p.Bounds).ToList())
            .Should().BeEmpty("крупные слова (в том числе шире самой картинки) не должны накладываться друг на друга");
    }
    
    private static List<string> FindIntersection(IReadOnlyList<Rectangle> rectangles)
    {
        var result = new List<string>();
        for (var i = 0; i < rectangles.Count; i++)
        for (var j = i + 1; j < rectangles.Count; j++)
            if (rectangles[i].IntersectsWith(rectangles[j]))
                result.Add($"№{i} {rectangles[i]} пересекается с №{j} {rectangles[j]}");
        return result;
    }
}