using System.Drawing;
using TagsCloud.Domain;

namespace TagsCloud.Tests.Support;

public static class TestSettings
{
    public static CloudSettings Create(
        int width = 800,
        int height = 600,
        int minFont = 12,
        int maxFont = 64,
        int padding = 24,
        string fontFamily = "Arial",
        Color? background = null,
        IReadOnlyList<Color>? palette = null) =>
        new(
            new ImageSettings(new Size(width, height), fontFamily, minFont, maxFont, background ?? Color.White, padding),
            palette ?? new[] { Color.Black });

    public static GenerationRequest Request(
        string inputPath = "input.txt",
        string outputPath = "output.png",
        string algorithm = "circular",
        string format = "png",
        CloudSettings? settings = null) =>
        new(new SourceSettings(inputPath), outputPath, algorithm, format, settings ?? Create());

    public static PlacedTag Placed(string text = "tag", int frequency = 1, Rectangle? bounds = null, int fontSize = 12, Color? color = null) =>
        new(new Tag(text, frequency), bounds ?? new Rectangle(0, 0, 10, 10), fontSize, color ?? Color.Black);
}
