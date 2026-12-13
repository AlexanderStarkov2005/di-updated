using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Application.Services;

public sealed class WordFrequencyCounter : IWordFrequencyCounter
{
    public IReadOnlyList<Tag> Count(IEnumerable<string> words) => words
        .GroupBy(word => word, StringComparer.OrdinalIgnoreCase)
        .Select(group => new Tag(group.Key, group.Count()))
        .OrderByDescending(tag => tag.Frequency)
        .ThenBy(tag => tag.Text, StringComparer.Ordinal)
        .ToArray();
}
