using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class ImageEncoderProvider(IEnumerable<IImageEncoder> encoders)
{
    private readonly IReadOnlyDictionary<string, IImageEncoder> _encodersByFormat = encoders
        .SelectMany(encoder => encoder.FormatName == "jpeg"
            ? new[] { (Format: "jpeg", Encoder: encoder), (Format: "jpg", Encoder: encoder) }
            : new[] { (Format: encoder.FormatName, Encoder: encoder) })
        .ToDictionary(entry => entry.Format, entry => entry.Encoder, StringComparer.OrdinalIgnoreCase);
    public IImageEncoder Get(string formatName) => _encodersByFormat.TryGetValue(formatName.TrimStart('.'), out var encoder)
        ? encoder
        : throw new NotSupportedException($"Unsupported image format '{formatName}'. Available formats: {string.Join(", ", _encodersByFormat.Keys)}");
}
