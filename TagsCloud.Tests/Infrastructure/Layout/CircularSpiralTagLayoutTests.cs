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
    private ITextMeasurer measurer = null!;
    private CircularSpiralTagLayout layout = null!;

    [SetUp]
    public void SetUp()
    {
        sizesPassedToAlgorithm = new List<Size>();
        
        measurer = TextMeasurerFake.Create();
        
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
    public void Arrange_OrdersByFrequency_AndTakesFontSizeFromMeasurer()
    {
        var tags = new[] { new Tag("a", 1), new Tag("b", 5), new Tag("c", 3) };

        var result = layout.Arrange(tags, settings);

        result.Select(p => p.Tag.Text).Should().Equal(new[] { "b", "c", "a" }, "самые частые слова должны размещаться первыми");
        result.Select(p => p.FontSize).Should().Equal(new[] { 50, 30, 10 },
            "кегль каждого тега должен быть тем, что вернул измеритель текста (в этом тесте — частота × 10)");
        A.CallTo(() => measurer.GetFontSize(5, 1, 5, 50, 10)).MustHaveHappened();
    }

    [Test]
    public void Arrange_PassesMeasuredSizesToAlgorithm_AndMapsRectanglesAndColorsToTagsInOrder()
    {
        var tags = new[] { new Tag("a", 1), new Tag("b", 5), new Tag("c", 3) };

        var result = layout.Arrange(tags, settings);
        
        sizesPassedToAlgorithm.Should().Equal(new[] { new Size(50, 50), new Size(30, 30), new Size(10, 10) },
            "алгоритму раскладки нужно передать размеры, которые измерил измеритель текста, в порядке размещения тегов");
        for (var i = 0; i < result.Count; i++)
        {
            result[i].Bounds.Should().Be(new Rectangle(new Point(i * 1000, 0), sizesPassedToAlgorithm[i]),
                $"i-му тегу (№{i}) должен достаться i-й прямоугольник из ответа алгоритма");
            ((int)result[i].Color.R).Should().Be(i, $"цвет тега №{i} должен запрашиваться по его порядковому индексу");
        }
    }
}