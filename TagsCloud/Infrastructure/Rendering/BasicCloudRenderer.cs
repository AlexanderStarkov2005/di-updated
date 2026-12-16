using System.Text;
using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class BasicCloudRenderer : ICloudRenderer
{
    public Bitmap Render(IReadOnlyList<PlacedTag> tags, CloudSettings settings)
    {
        var rectangles = tags.Select(tag => tag.Bounds).ToArray();
        var cloudBounds = rectangles.Length == 0 ? new Rectangle(0, 0, 1, 1) : rectangles.Aggregate(Rectangle.Union);

        var cloudWidth = cloudBounds.Width + 2 * settings.Image.Padding;
        var cloudHeight = cloudBounds.Height + 2 * settings.Image.Padding;
        
        if (settings.Image.Size.Width < cloudWidth ||
            settings.Image.Size.Height < cloudHeight)
        {
            throw new ArgumentOutOfRangeException(nameof(settings.Image.Size), GetOutOfRangeExceptionMessage(cloudWidth, 
                cloudHeight, 
                settings.Image.Size.Width, 
                settings.Image.Size.Height));
        }
        
        using var bitmap = new Bitmap(settings.Image.Size.Width, settings.Image.Size.Height);
        using var graphics = Graphics.FromImage(bitmap);
        
        graphics.Clear(settings.Image.BackgroundColor);
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        graphics.TranslateTransform((settings.Image.Size.Width - cloudBounds.Width) / 2 - cloudBounds.Left, 
            (settings.Image.Size.Height - cloudBounds.Height) / 2 - cloudBounds.Top);
        
        foreach (var tag in tags)
        {
            using var font = new Font(settings.Image.FontFamily, tag.FontSize);
            using var brush = new SolidBrush(tag.Color);
            graphics.DrawString(tag.Tag.Text, font, brush, tag.Bounds.Location);
        }
        return (Bitmap)bitmap.Clone();
    }

    private string GetOutOfRangeExceptionMessage(int cloudWidth, int cloudHeight, int imageWidth, int imageHeight)
    {
        return new StringBuilder("Size of the cloud is bigger than the one you set, ")
            .Append(cloudWidth > imageWidth? $"width exceeding: {cloudWidth - imageWidth} " : "")
            .Append(cloudHeight > imageHeight? $"height exceeding: {cloudHeight - imageHeight} " : "")
            .ToString();
    }
}
