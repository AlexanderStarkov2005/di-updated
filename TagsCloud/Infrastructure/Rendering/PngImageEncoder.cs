using System.Drawing.Imaging;
using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class PngImageEncoder : IImageEncoder
{
    public string FormatExtension => ".png";
    public string SaveToPath(Bitmap bitmap, string path)
    {
        var fullPath = Path.GetFullPath(Path.ChangeExtension(path, FormatExtension));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        //bitmap.Save(fullPath, ImageFormat.Png);
        return fullPath;
    }
}
