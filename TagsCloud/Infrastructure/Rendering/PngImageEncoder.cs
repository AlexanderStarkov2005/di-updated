using System.Drawing;
using System.Drawing.Imaging;
using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class PngImageEncoder : IImageEncoder
{
    public string FormatName => "png";
    public string FileExtension => ".png";
    public string SaveToPath(Bitmap bitmap, string path)
    {
        var fullPath = Path.GetFullPath(Path.ChangeExtension(path, FileExtension));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        bitmap.Save(fullPath, ImageFormat.Png);
        return fullPath;
    }
}
