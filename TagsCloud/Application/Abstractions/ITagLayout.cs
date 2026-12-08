using TagsCloud.Domain;

namespace TagsCloud.Application.Abstractions;

public interface ITagLayout
{
    IReadOnlyList<PlacedTag> Arrange(IReadOnlyList<Tag> tags, CloudOptions options);
}
