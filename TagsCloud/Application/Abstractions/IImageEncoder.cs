using System.Drawing;

namespace TagsCloud.Application.Abstractions;

public interface IImageEncoder
{
    void Save(Bitmap image, string outputPath);
}
