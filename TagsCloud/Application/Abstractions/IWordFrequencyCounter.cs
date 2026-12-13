namespace TagsCloud.Application.Abstractions;

public interface IWordFrequencyCounter
{
    IReadOnlyList<TagsCloud.Domain.Tag> Count(IEnumerable<string> words);
}
