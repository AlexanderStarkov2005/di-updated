using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Layout;

public sealed class CircularSpiralTagLayout(ICloudLayoutAlgorithm circularLayouter, IColorPicker colorPicker) : ITagLayout
{
    public string Name => "circular";
    public IReadOnlyList<PlacedTag> Arrange(IReadOnlyList<Tag> tags, CloudSettings settings)
    {
        var orderedTags = tags.OrderByDescending(tag => tag.Frequency).ToArray();
        if (orderedTags.Length == 0) return Array.Empty<PlacedTag>();
        var min = orderedTags.Select(tag => tag.Frequency).Min();
        var max = orderedTags.Select(tag => tag.Frequency).Max();
        var sizes = orderedTags.Select(tag => Measure(tag.Text, GetFontSize(tag.Frequency, min, max, settings.Image), settings.Image.FontFamily)).ToArray();
        var rectangles = circularLayouter.Arrange(sizes);
        return orderedTags.Select((tag, i) => new PlacedTag(tag, rectangles[i], GetFontSize(tag.Frequency, min, max, settings.Image), colorPicker.Pick(i, settings))).ToArray();
    }
    private static int GetFontSize(int frequency, int min, int max, ImageSettings settings) => max == min 
        ? settings.MaxFontSize 
        : settings.MinFontSize + (int)Math.Round((frequency - min) / (double)(max - min) 
                                                 * (settings.MaxFontSize - settings.MinFontSize));
    private static Size Measure(string text, int fontSize, string family)
    {
        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        using var font = new Font(family, fontSize);
        var size = graphics.MeasureString(text, font);
        return new Size((int)Math.Ceiling(size.Width) + 4, (int)Math.Ceiling(size.Height) + 2);
    }
}
