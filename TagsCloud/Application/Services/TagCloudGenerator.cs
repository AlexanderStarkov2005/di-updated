using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Application.Services;

public sealed class TagCloudGenerator(
    IWordSource wordSource,
    IWordPreprocessor preprocessor,
    WordFrequencyCounter frequencyCounter,
    ITagLayout layout,
    ICloudRenderer renderer)
{
    public void Generate(string inputPath, string outputPath, CloudOptions options)
    {
        var normalizedWords = preprocessor.Process(wordSource.ReadWords(inputPath));
        var tags = frequencyCounter.Count(normalizedWords);
        var placedTags = layout.Arrange(tags, options);
        renderer.Save(placedTags, options, outputPath);
    }
}
