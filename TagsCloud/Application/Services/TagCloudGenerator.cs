using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Application.Services;

public sealed class TagCloudGenerator(
    IWordSourceFactory sourceFactory,
    IWordPreprocessor wordPreprocessor,
    IWordFrequencyCounter wordFrequencyCounter,
    ITagCloudAlgorithmFactory algorithmFactory,
    ICloudRenderer cloudRenderer,
    IImageEncoderFactory imageEncoderFactory)
{
    public GenerationResult Generate(GenerationRequest request)
    {
        var source = sourceFactory.Create(request.Source.Path);
        var words = wordPreprocessor.NormalizeAndFilter(source.ReadWords(request.Source.Path));
        var tags = wordFrequencyCounter.Count(words);
        var algorithm = algorithmFactory.Create(request.AlgorithmName);
        var placedTags = algorithm.Arrange(tags, request.Settings);
        var image = cloudRenderer.Render(placedTags, request.Settings);
        using (image)
        {
            var encoder = imageEncoderFactory.Create(request.ImageFormatName);
            var outputPath = encoder.SaveToPath(image, request.OutputPath);
            return new GenerationResult(outputPath, tags.Count);
        }
    }
}
