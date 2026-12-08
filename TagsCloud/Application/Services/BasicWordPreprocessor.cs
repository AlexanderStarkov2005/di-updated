using TagsCloud.Application.Abstractions;

namespace TagsCloud.Application.Services;

public sealed class BasicWordPreprocessor(IStopWordProvider stopWords, IWordNormalizer normalizer) : IWordPreprocessor
{
    public IEnumerable<string> Process(IEnumerable<string> words) => words
        .Select(normalizer.Normalize)
        .Where(word => word.Length > 1)
        .Where(word => !stopWords.GetWords().Contains(word));
}
