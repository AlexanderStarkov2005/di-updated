namespace TagsCloud.Application.Abstractions;

public interface IWordSource
{
    string Extension { get; }
    IEnumerable<string> ReadWords(string path);
}
