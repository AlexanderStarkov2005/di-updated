using System.Drawing;
using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Layout;

public sealed class GridTagCloudAlgorithm(IColorPicker colorPicker) : ITagCloudAlgorithm
{
    public string Name => "grid";

    public IReadOnlyList<PlacedTag> Arrange(IReadOnlyList<Tag> tags, CloudSettings settings)
    {
        var orderedTags = tags.OrderByDescending(tag => tag.Frequency).ToArray();
        if (orderedTags.Length == 0) return Array.Empty<PlacedTag>();

        var minimum = orderedTags.Min(tag => tag.Frequency);
        var maximum = orderedTags.Max(tag => tag.Frequency);
        var columnCount = Math.Max(1, (int)Math.Sqrt(orderedTags.Length));
        var cellWidth = Math.Max(120, settings.Image.Size.Width / columnCount);
        var cellHeight = settings.Image.MaxFontSize + 20;
        var actualColumns = Math.Max(1, settings.Image.Size.Width / cellWidth);

        return orderedTags.Select((tag, index) =>
        {
            var fontSize = maximum == minimum
                ? settings.Image.MaxFontSize
                : settings.Image.MinFontSize + (int)Math.Round((tag.Frequency - minimum) / (double)(maximum - minimum) * (settings.Image.MaxFontSize - settings.Image.MinFontSize));
            var bounds = new Rectangle(index % actualColumns * cellWidth, index / actualColumns * cellHeight, cellWidth, cellHeight);
            return new PlacedTag(tag, bounds, fontSize, colorPicker.Pick(index, settings));
        }).ToArray();
    }
}
