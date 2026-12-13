using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;
using TagsCloud.Infrastructure.Layout;
using TagsCloud.Infrastructure.Rendering;
using TagsCloud.Infrastructure.WordSource;

namespace TagsCloud.Application.Services;

public sealed class TagCloudGenerator(
    WordSourceProvider wordSourceProvider,
    IWordPreprocessor wordPreprocessor,
    IWordFrequencyCounter wordFrequencyCounter,
    TagLayoutProvider tagLayoutProvider,
    ICloudRenderer cloudRenderer,
    ImageEncoderProvider imageEncoderProvider)
{
    public GenerationResult Generate(GenerationRequest request)
    {
        var source = wordSourceProvider.Create(request.Source.Path);
        var words = wordPreprocessor.NormalizeAndFilter(source.ReadWords(request.Source.Path));
        var tags = wordFrequencyCounter.Count(words);
        var algorithm = tagLayoutProvider.Get(request.AlgorithmName);
        var placedTags = algorithm.Arrange(tags, request.Settings);
        var image = cloudRenderer.Render(placedTags, request.Settings);
        using (image)
        {
            var encoder = imageEncoderProvider.Get(request.ImageFormatName);
            var outputPath = encoder.SaveToPath(image, request.OutputPath);
            return new GenerationResult(outputPath, tags.Count);
        }
    }
}
