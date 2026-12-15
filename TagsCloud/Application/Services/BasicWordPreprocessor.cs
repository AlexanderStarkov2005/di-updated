using System.Text.RegularExpressions;
using TagsCloud.Application.Abstractions;

namespace TagsCloud.Application.Services;

public sealed partial class BasicWordPreprocessor(IBoringWordProvider boringWordProvider) : IWordPreprocessor
{
    [GeneratedRegex("[\\p{L}\\p{M}]+(?:['’][\\p{L}\\p{M}]+)*", RegexOptions.CultureInvariant)]
    private static partial Regex WordPattern();

    public IEnumerable<string> NormalizeAndFilter(IEnumerable<string> words)
    {
        var boringWords = boringWordProvider.GetBoringWords();
        return words.SelectMany(line => WordPattern().Matches(line).Select(match => match.Value))
            .Select(word => word.Trim().ToLowerInvariant())
            .Where(word => !boringWords.Contains(word));
    }
}
