using TagsCloud.Domain;

namespace TagsCloud.Application.Abstractions;

public interface ITagCloudAlgorithm
{
    string Name { get; }
    IReadOnlyList<PlacedTag> Arrange(IReadOnlyList<Tag> tags, CloudSettings settings);
}
