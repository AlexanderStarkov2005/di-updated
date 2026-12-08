namespace TagsCloud.Application.Abstractions;

public interface IStopWordProvider
{
    IReadOnlySet<string> GetWords();
}
