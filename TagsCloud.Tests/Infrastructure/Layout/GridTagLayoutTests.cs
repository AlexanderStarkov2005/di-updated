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
    private readonly GridTagLayout layout = new(A.Fake<IColorPicker>(), A.Fake<ITextMeasurer>());

    private static Tag[] Tags(int count) =>
        Enumerable.Range(0, count).Select(i => new Tag($"w{i}", count - i)).ToArray();

    [Test]
    public void Arrange_FourTags_FormTwoByTwoGrid()
    {
        var result = layout.Arrange(Tags(4), TestSettings.Create(width: 1200, height: 800, maxFont: 64));

        result.Select(p => p.Bounds).Should().Equal(new[]
        {
            new Rectangle(0, 0, 600, 84), new Rectangle(600, 0, 600, 84),
            new Rectangle(0, 84, 600, 84), new Rectangle(600, 84, 600, 84)
        }, "4 тега на картинке 1200 px должны лечь в сетку 2×2 с ячейками 600×84 (высота = максимальный кегль + 20)");
    }

    [Test]
    public void Arrange_NarrowImage_FallsBackToSingleColumn()
    {
        var result = layout.Arrange(Tags(4), TestSettings.Create(width: 100, height: 800, maxFont: 64));

        result.Select(p => p.Bounds.X).Should().AllBeEquivalentTo(0, "в узкую картинку помещается только один столбец");
        result.Select(p => p.Bounds.Y).Should().Equal(new[] { 0, 84, 168, 252 }, "ячейки должны идти друг под другом");
    }
}
