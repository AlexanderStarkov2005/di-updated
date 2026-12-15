using System.Drawing.Imaging;
using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class JpegImageEncoder : IImageEncoder
{
    public string FormatExtension => ".jpg";
    public string SaveToPath(Bitmap bitmap, string path)
    {
        var fullPath = Path.GetFullPath(Path.ChangeExtension(path, FormatExtension));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        bitmap.Save(fullPath, ImageFormat.Jpeg);
        return fullPath;
    }
}
