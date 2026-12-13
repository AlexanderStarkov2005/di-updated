namespace TagsCloud.Application.Abstractions;

public interface IWordFrequencyCounter
{
    IReadOnlyList<Domain.Tag> Count(IEnumerable<string> words);
}
