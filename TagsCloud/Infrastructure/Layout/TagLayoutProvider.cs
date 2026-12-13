using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Layout;

public sealed class TagLayoutProvider(IEnumerable<ITagLayout> algorithms) 
{
    private readonly IReadOnlyDictionary<string, ITagLayout> _algorithmsByName = algorithms.ToDictionary(item => item.Name, StringComparer.OrdinalIgnoreCase);

    public ITagLayout Get(string algorithmName) => _algorithmsByName.TryGetValue(algorithmName, out var algorithm)
        ? algorithm
        : throw new NotSupportedException($"Unknown layout algorithm '{algorithmName}'. Available: {string.Join(", ", _algorithmsByName.Keys)}");
}
