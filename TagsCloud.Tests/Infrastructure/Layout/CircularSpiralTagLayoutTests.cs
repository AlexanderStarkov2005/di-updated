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
public class CircularSpiralTagLayoutTests
{
    private readonly CloudSettings settings = TestSettings.Create(minFont: 10, maxFont: 50);
    private List<Size> sizesPassedToAlgorithm = null!;
    private CircularSpiralTagLayout layout = null!;

    [SetUp]
    public void SetUp()
    {
        sizesPassedToAlgorithm = new List<Size>();
        
        var measurer = new BasicTextMeasurer();
        
        var algorithm = A.Fake<ICloudLayoutAlgorithm>();
        A.CallTo(() => algorithm.Arrange(A<IEnumerable<Size>>._)).ReturnsLazily((IEnumerable<Size> sizes) =>
        {
            var list = sizes.ToList();
            sizesPassedToAlgorithm.AddRange(list);
            return list.Select((size, i) => new Rectangle(new Point(i * 1000, 0), size)).ToList();
        });
        
        var picker = A.Fake<IColorPicker>();
        A.CallTo(() => picker.Pick(A<int>._, A<CloudSettings>._))
            .ReturnsLazily((int index, CloudSettings _) => Color.FromArgb(255, index, 0, 0));

        layout = new CircularSpiralTagLayout(algorithm, picker, measurer);
    }

    [Test]
    public void Arrange_OrdersByFrequency_AndScalesFontLinearlyBetweenMinAndMax()
    {
        var tags = new[] { new Tag("a", 1), new Tag("b", 5), new Tag("c", 3) };

        var result = layout.Arrange(tags, settings);

        result.Select(p => p.Tag.Text).Should().Equal(new[] { "b", "c", "a" }, "самые частые слова должны размещаться первыми");
        result.Select(p => p.FontSize).Should().Equal(new[] { 50, 30, 10 },
            "кегль растёт линейно от минимального (частота 1) к максимальному (частота 5)");
    }

    [Test]
    public void Arrange_AllFrequenciesEqual_UsesMaxFontSize()
    {
        var result = layout.Arrange(new[] { new Tag("a", 2), new Tag("b", 2) }, settings);

        result.Select(p => p.FontSize).Should().AllBeEquivalentTo(50,
            "при одинаковой частоте всех слов диапазон вырожден, и все слова должны получить максимальный кегль (без деления на ноль)");
    }

    [Test]
    public void Arrange_MeasuresTextByFont_AndMapsRectanglesAndColorsToTagsInOrder()
    {
        var tags = new[] { new Tag("a", 1), new Tag("b", 5), new Tag("c", 3) };

        var result = layout.Arrange(tags, settings);

        sizesPassedToAlgorithm.Should().HaveCount(3, "алгоритму раскладки нужно передать размер каждого слова");
        sizesPassedToAlgorithm[0].Width.Should().BeGreaterThan(sizesPassedToAlgorithm[1].Width, "слово с кеглем 50 шире слова с кеглем 30");
        sizesPassedToAlgorithm[1].Width.Should().BeGreaterThan(sizesPassedToAlgorithm[2].Width, "слово с кеглем 30 шире слова с кеглем 10");
        for (var i = 0; i < result.Count; i++)
        {
            result[i].Bounds.Should().Be(new Rectangle(new Point(i * 1000, 0), sizesPassedToAlgorithm[i]),
                $"i-му тегу (№{i}) должен достаться i-й прямоугольник из ответа алгоритма");
            ((int)result[i].Color.R).Should().Be(i, $"цвет тега №{i} должен запрашиваться по его порядковому индексу");
        }
    }
}
