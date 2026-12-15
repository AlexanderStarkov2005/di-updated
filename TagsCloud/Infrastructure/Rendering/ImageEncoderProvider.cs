using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class ImageEncoderProvider(IEnumerable<IImageEncoder> encoders)
{
    private readonly IReadOnlyDictionary<string, IImageEncoder> _encodersByExtension = encoders.ToDictionary(entry => entry.FormatExtension, StringComparer.OrdinalIgnoreCase);
    
    public IImageEncoder Get(string formatExtension) => _encodersByExtension.TryGetValue(formatExtension, out var encoder)
        ? encoder
        : throw new NotSupportedException($"Unsupported image format extension '{formatExtension}'. Available formats: {string.Join(", ", _encodersByExtension.Keys)}");
}
