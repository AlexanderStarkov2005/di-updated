using System.Drawing;
using TagsCloud.Algorithm.TagCloudVisualization;
using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Layout;

public sealed class CircularSpiralTagLayout : ITagLayout
{
    public IReadOnlyList<PlacedTag> Arrange(IReadOnlyList<Tag> tags, CloudOptions options)
    {
        var layouter = new CircularCloudLayouter(new Point(0, 0));
        var maximum = tags.Count == 0 ? 1 : tags.Max(tag => tag.Frequency);
        var minimum = tags.Count == 0 ? 1 : tags.Min(tag => tag.Frequency);
        var placed = new List<PlacedTag>();

        foreach (var tag in tags.OrderByDescending(item => item.Frequency))
        {
            var fontSize = GetFontSize(tag.Frequency, minimum, maximum, options);
            var measuredSize = Measure(tag.Text, fontSize, options.FontFamily);
            var bounds = layouter.PutNextRectangle(measuredSize);
            placed.Add(new PlacedTag(tag, bounds, fontSize, options.Palette[placed.Count % options.Palette.Count]));
        }

        return placed;
    }

    private static int GetFontSize(int frequency, int minimum, int maximum, CloudOptions options)
    {
        throw new NotImplementedException();
    }

    private static Size Measure(string text, int fontSize, string fontFamily)
    {
        throw new NotImplementedException();
    }
}
