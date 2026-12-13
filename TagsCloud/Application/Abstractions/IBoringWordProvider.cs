namespace TagsCloud.Application.Abstractions;

public interface IBoringWordProvider
{
    IReadOnlySet<string> GetBoringWords();
}
