using System.Drawing;
using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Layout;

public sealed class GridTagLayout(IColorPicker colorPicker) : ITagLayout
{
    private const int HorizontalPadding = 12;
    private const int VerticalPadding = 8;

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
        
        var availableWidth = settings.Image.Size.Width;

        var result = new List<PlacedTag>(orderedTags.Length);
        

        
        var min = orderedTags.Select(tag => tag.Frequency).Min();
        var max = orderedTags.Select(tag => tag.Frequency).Max();
        
        var x = 0;
        var y = 0;
        var rowHeight = 0;

        for (var index = 0; index < orderedTags.Length; index++)
        {
            var tag = orderedTags[index];

            var fontSize = GetFontSize(tag.Frequency, min, max, settings.Image);

            var measuredSize = Measure(tag.Text, fontSize, settings.Image.FontFamily);
            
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
    
    private static int GetFontSize(int frequency, int min, int max, ImageSettings settings) => max == min
        ? settings.MaxFontSize
        : settings.MinFontSize + (int)Math.Round(
            (frequency - min) / (double)(max - min)
            * (settings.MaxFontSize - settings.MinFontSize));
    
    private static Size Measure(string text, int fontSize, string family)
    {
        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        using var font = new Font(family, fontSize);
        var size = graphics.MeasureString(text, font);
        return new Size((int)Math.Ceiling(size.Width) + HorizontalPadding * 2, (int)Math.Ceiling(size.Height)+ VerticalPadding * 2);
    }
}