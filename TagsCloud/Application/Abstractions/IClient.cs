namespace TagsCloud.Application.Abstractions;

public interface IClient
{
    Task RunAsync(string[] args);
}
