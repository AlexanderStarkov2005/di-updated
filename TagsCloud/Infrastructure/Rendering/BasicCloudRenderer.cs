using System.Drawing;
using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class BasicCloudRenderer(IImageEncoder encoder) : ICloudRenderer
{
    public void Save(IReadOnlyList<PlacedTag> tags, CloudOptions options, string outputPath)
    {
        Bitmap image = null;

        using (image)
            encoder.Save(image, outputPath);
    }
}
