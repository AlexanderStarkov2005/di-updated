using System.Drawing;

namespace TagsCloud.Application.Abstractions;

public interface IImageEncoder
{
    string FormatName { get; }
    string FileExtension { get; }
    string SaveToPath(Bitmap bitmap, string path);
}
