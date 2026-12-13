using System.Drawing;
using TagsCloud.Domain;

namespace TagsCloud.Application.Abstractions;

public interface ICloudRenderer
{
    Bitmap Render(IReadOnlyList<PlacedTag> tags, CloudSettings settings);
}
