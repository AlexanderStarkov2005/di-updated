using TagsCloud.Application.Abstractions;
using TagsCloud.Application.Services;
using TagsCloud.Domain;

namespace TagsCloud.Presentation.Console;

public sealed class ConsoleClient(TagCloudGenerator generator) : IClient
{
    public Task RunAsync(string[] args)
    {
        var options = CommandLineOptions.Parse(args);
        var settings = new CloudSettings(new ImageSettings(options.ImageSize, options.FontFamily, options.MinFontSize, options.MaxFontSize, options.BackgroundColor, 24), options.Palette);
        var request = new GenerationRequest(new SourceSettings(options.InputPath), options.OutputPath, options.Algorithm, options.ImageFormatExtension, settings);
        var result = generator.Generate(request);
        System.Console.WriteLine($"Saved {result.TagCount} tags to {result.OutputPath}");
        return Task.CompletedTask;
    }
}
