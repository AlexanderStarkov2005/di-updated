using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.WordSource;

public sealed class WordSourceProvider(IEnumerable<IWordSource> wordSources) 
{
    private readonly IReadOnlyDictionary<string, IWordSource> _sourcesByExtensions = wordSources.ToDictionary(item => item.Extension, StringComparer.OrdinalIgnoreCase);

    public IWordSource Create(string filePath) => _sourcesByExtensions.TryGetValue(Path.GetExtension(filePath), out var factory)
        ? factory
        : throw new NotSupportedException($"Unsupported input file extension '{Path.GetExtension(filePath)}'.");
}
