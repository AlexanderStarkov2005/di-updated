namespace TagsCloud.Application.Abstractions;

public interface IWordSource
{
    IEnumerable<string> ReadWords(string path);
}
