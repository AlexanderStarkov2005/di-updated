using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.WordSource;

public sealed class TextFileWordSource : IWordSource
{
    public string Extension => ".txt";
    public IEnumerable<string> ReadWords(string path) => File.ReadLines(path);
}
