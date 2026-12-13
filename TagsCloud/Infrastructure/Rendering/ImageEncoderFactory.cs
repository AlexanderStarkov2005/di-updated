using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class ImageEncoderFactory(IEnumerable<IImageEncoder> encoders) : IImageEncoderFactory
{
    private readonly IReadOnlyDictionary<string, IImageEncoder> byFormat = encoders
        .SelectMany(encoder => encoder.FormatName == "jpeg"
            ? new[] { (Format: "jpeg", Encoder: encoder), (Format: "jpg", Encoder: encoder) }
            : new[] { (Format: encoder.FormatName, Encoder: encoder) })
        .ToDictionary(entry => entry.Format, entry => entry.Encoder, StringComparer.OrdinalIgnoreCase);
    public IImageEncoder Create(string formatName) => byFormat.TryGetValue(formatName.TrimStart('.'), out var encoder)
        ? encoder
        : throw new NotSupportedException($"Unsupported image format '{formatName}'. Available formats: {string.Join(", ", byFormat.Keys)}");
}
