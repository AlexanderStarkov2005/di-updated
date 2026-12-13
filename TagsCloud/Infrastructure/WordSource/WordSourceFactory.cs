using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.WordSource;

public sealed class WordSourceFactory : IWordSourceFactory
{
    private static readonly IReadOnlyDictionary<string, Func<IWordSource>> SourceFactories = new Dictionary<string, Func<IWordSource>>(StringComparer.OrdinalIgnoreCase)
    {
        [".txt"] = () => new TextFileWordSource(),
        [".docx"] = () => new DocxWordSource()
    };

    public IWordSource Create(string filePath) => SourceFactories.TryGetValue(Path.GetExtension(filePath), out var factory)
        ? factory()
        : throw new NotSupportedException($"Unsupported input file extension '{Path.GetExtension(filePath)}'.");
}
