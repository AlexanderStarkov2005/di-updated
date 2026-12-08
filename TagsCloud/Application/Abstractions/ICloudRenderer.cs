using TagsCloud.Domain;

namespace TagsCloud.Application.Abstractions;

public interface ICloudRenderer
{
    void Save(IReadOnlyList<PlacedTag> tags, CloudOptions options, string outputPath);
}
