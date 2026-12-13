using TagsCloud.Domain;

namespace TagsCloud.Application.Abstractions;

public interface ITagCloudAlgorithmFactory
{
    ITagCloudAlgorithm Create(string algorithmName);
}
