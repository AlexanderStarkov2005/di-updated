using System.Drawing;
using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Layout;

public sealed class GridTagLayout(IColorPicker colorPicker, ITextMeasurer textMeasurer) : ITagLayout
{
    public string Name => "grid";

    public IReadOnlyList<PlacedTag> Arrange(
        IReadOnlyList<Tag> tags,
        CloudSettings settings)
    {
        var orderedTags = tags
            .OrderByDescending(tag => tag.Frequency)
            .ToArray();
        if (orderedTags.Length == 0)
            return Array.Empty<PlacedTag>();
        
        var availableWidth = settings.Image.Size.Width - settings.Image.Padding * 2;
        var result = new List<PlacedTag>(orderedTags.Length);
        
        var min = orderedTags.Select(tag => tag.Frequency).Min();
        var max = orderedTags.Select(tag => tag.Frequency).Max();
        var x = 0;
        var y = 0;
        var rowHeight = 0;

        for (var index = 0; index < orderedTags.Length; index++)
        {
            var tag = orderedTags[index];
            var fontSize = textMeasurer.GetFontSize(tag.Frequency, min, max, settings.Image.MaxFontSize, settings.Image.MinFontSize);
            var measuredSize = textMeasurer.Measure(tag.Text, fontSize, settings.Image.FontFamily);
            if (x > 0 && x + measuredSize.Width > availableWidth)
            {
                x = 0;
                y += rowHeight;
                rowHeight = 0;
            }

            var bounds = new Rectangle(new Point(x, y), measuredSize);

            result.Add(new PlacedTag(
                tag,
                bounds,
                fontSize,
                colorPicker.Pick(index, settings)));

            x += measuredSize.Width;
            rowHeight = Math.Max(rowHeight, measuredSize.Height);
        }

        return result;
    }
}