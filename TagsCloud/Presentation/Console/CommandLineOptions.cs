using System.Drawing;
using System.Globalization;

namespace TagsCloud.Presentation.Console;

public sealed record CommandLineOptions(string InputPath, string OutputPath, string Algorithm, string ImageFormat, Size ImageSize, string FontFamily, int MinFontSize, int MaxFontSize, Color BackgroundColor, IReadOnlyList<Color> Palette)
{
    public static CommandLineOptions Parse(string[] args)
    {
        var values = args.Select(argument => argument.Split('=', 2))
            .Where(parts => parts.Length == 2)
            .ToDictionary(parts => parts[0].TrimStart('-'), parts => parts[1], StringComparer.OrdinalIgnoreCase);
        var dimensions = Get(values, "size", "1200x800").Split('x');
        if (dimensions.Length != 2 || !int.TryParse(dimensions[0], out var width) || !int.TryParse(dimensions[1], out var height) || width <= 0 || height <= 0)
            throw new ArgumentException("--size must be WIDTHxHEIGHT with positive numbers.");

        var minimum = ParsePositiveInt(values, "min-font", 12);
        var maximum = ParsePositiveInt(values, "max-font", 64);
        if (minimum > maximum) throw new ArgumentException("--min-font must be no greater than --max-font.");

        var palette = Get(values, "colors", "#2F4F4F,#B22222,#4682B4,#DAA520")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseColor).ToArray();
        if (palette.Length == 0) throw new ArgumentException("--colors must contain at least one color.");

        return new CommandLineOptions(
            Get(values, "input", "words.txt"), Get(values, "output", "cloud.png"), Get(values, "algorithm", "circular"), Get(values, "format", "png"),
            new Size(width, height), Get(values, "font", "Arial"), minimum, maximum, ParseColor(Get(values, "background", "#FFFFFF")), palette);
    }

    private static string Get(IReadOnlyDictionary<string, string> values, string name, string defaultValue) => values.GetValueOrDefault(name, defaultValue);
    private static int ParsePositiveInt(IReadOnlyDictionary<string, string> values, string name, int defaultValue) =>
        int.TryParse(Get(values, name, defaultValue.ToString(CultureInfo.InvariantCulture)), out var result) && result > 0
            ? result
            : throw new ArgumentException($"--{name} must be a positive integer.");
    private static Color ParseColor(string value) => ColorTranslator.FromHtml(value);
}
