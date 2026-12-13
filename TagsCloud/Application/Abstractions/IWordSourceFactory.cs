namespace TagsCloud.Application.Abstractions;

public interface IWordSourceFactory
{
    IWordSource Create(string filePath);
}
