using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Layout;

public sealed class TagLayoutProvider(IEnumerable<ITagLayout> tagLayouts) 
{
    private readonly IReadOnlyDictionary<string, ITagLayout> _tagLayoutsByName = tagLayouts.ToDictionary(item => item.Name, StringComparer.OrdinalIgnoreCase);

    public ITagLayout Get(string algorithmName) => _tagLayoutsByName.TryGetValue(algorithmName, out var algorithm)
        ? algorithm
        : throw new NotSupportedException($"Unknown layout algorithm '{algorithmName}'. Available: {string.Join(", ", _tagLayoutsByName.Keys)}");
}
