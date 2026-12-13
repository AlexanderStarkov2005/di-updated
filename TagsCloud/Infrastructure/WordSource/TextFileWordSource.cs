using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.WordSource;

/// <summary>Базовый TXT источник: каждую строку разбивает на лексические токены.</summary>
public sealed class TextFileWordSource : IWordSource
{
    public IEnumerable<string> ReadWords(string path) => File.ReadLines(path);
}
