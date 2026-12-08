using TagsCloud.Domain;

namespace TagsCloud.Application.Services;

public sealed class WordFrequencyCounter
{
    public IReadOnlyList<Tag> Count(IEnumerable<string> words) => words
        .GroupBy(word => word, StringComparer.OrdinalIgnoreCase)
        .Select(group => new Tag(group.Key, group.Count()))
        .OrderByDescending(tag => tag.Frequency)
        .ToArray();
}
