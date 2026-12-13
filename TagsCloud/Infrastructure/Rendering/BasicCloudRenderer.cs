using System.Drawing;
using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class BasicCloudRenderer : ICloudRenderer
{
    public Bitmap Render(IReadOnlyList<PlacedTag> tags, CloudSettings settings)
    {
        var rectangles = tags.Select(tag => tag.Bounds).ToArray();
        var cloudBounds = rectangles.Length == 0 ? new Rectangle(0, 0, 1, 1) : rectangles.Aggregate(Rectangle.Union);
        var imageWidth = Math.Max(settings.Image.Size.Width, cloudBounds.Width + 2 * settings.Image.Padding);
        var imageHeight = Math.Max(settings.Image.Size.Height, cloudBounds.Height + 2 * settings.Image.Padding);
        using var bitmap = new Bitmap(imageWidth, imageHeight);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(settings.Image.BackgroundColor);
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        graphics.TranslateTransform((imageWidth - cloudBounds.Width) / 2 - cloudBounds.Left, (imageHeight - cloudBounds.Height) / 2 - cloudBounds.Top);
        foreach (var tag in tags)
        {
            using var font = new Font(settings.Image.FontFamily, tag.FontSize);
            using var brush = new SolidBrush(tag.Color);
            graphics.DrawString(tag.Tag.Text, font, brush, tag.Bounds.Location);
        }
        return (Bitmap)bitmap.Clone();
    }
}
