using System.Drawing;
using System.Drawing.Imaging;
using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class PngImageEncoder : IImageEncoder
{
    public void Save(Bitmap image, string outputPath)
    {
        var fullPath = Path.GetFullPath(outputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        image.Save(fullPath, ImageFormat.Png);
    }
}
