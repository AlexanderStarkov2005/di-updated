using System.Drawing;
using TagsCloud.Domain;

namespace TagsCloud.Application.Abstractions;

public interface ITagLayout
{
    string Name { get; }
    IReadOnlyList<PlacedTag> Arrange(IReadOnlyList<Tag> tags, CloudSettings settings);
}
