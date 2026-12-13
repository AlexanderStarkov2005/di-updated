using System.Drawing;
using System.Drawing.Imaging;
using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class JpegImageEncoder : IImageEncoder
{
    public string FileExtension => ".jpg";
    public string FormatName => "jpeg";
    public string SaveToPath(Bitmap bitmap, string path)
    {
        var fullPath = Path.GetFullPath(Path.ChangeExtension(path, ".jpg"));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        bitmap.Save(fullPath, ImageFormat.Jpeg);
        return fullPath;
    }
}
