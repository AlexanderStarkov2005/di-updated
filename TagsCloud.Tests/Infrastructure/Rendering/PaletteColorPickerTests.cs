using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Infrastructure.Rendering;
using TagsCloud.Tests.Support;

namespace TagsCloud.Tests.Infrastructure.Rendering;

[TestFixture]
public class PaletteColorPickerTests
{
    private readonly PaletteColorPicker picker = new();

    [Test]
    public void Pick_EmptyPalette_ReturnsBlack()
    {
        picker.Pick(3, TestSettings.Create(palette: Array.Empty<Color>())).ToArgb().Should().Be(Color.Black.ToArgb(),
            "при пустой палитре слова нужно рисовать чёрным");
    }

    [TestCase(1, 1)]
    [TestCase(3, 0)]
    [TestCase(7, 1)]
    public void Pick_WrapsAroundPalette(int index, int expectedIndex)
    {
        var palette = new[] { Color.Red, Color.Green, Color.Blue };

        var color = picker.Pick(index, TestSettings.Create(palette: palette));

        color.ToArgb().Should().Be(palette[expectedIndex].ToArgb(),
            $"для индекса {index} при трёх цветах в палитре должен быть взят цвет №{expectedIndex} (палитра зациклена)");
    }
}
