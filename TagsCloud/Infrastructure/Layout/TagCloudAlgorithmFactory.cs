using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Layout;

public sealed class TagCloudAlgorithmFactory(IEnumerable<ITagCloudAlgorithm> algorithms) : ITagCloudAlgorithmFactory
{
    private readonly IReadOnlyDictionary<string, ITagCloudAlgorithm> algorithmsByName = algorithms.ToDictionary(item => item.Name, StringComparer.OrdinalIgnoreCase);

    public ITagCloudAlgorithm Create(string algorithmName) => algorithmsByName.TryGetValue(algorithmName, out var algorithm)
        ? algorithm
        : throw new NotSupportedException($"Unknown layout algorithm '{algorithmName}'. Available: {string.Join(", ", algorithmsByName.Keys)}");
}
