namespace TagsCloud.Presentation.Gui;

public static class PaletteParser
{
    public static Color[] Parse(string text)
    {
        var colors = text
            .Split(
                new[] { ',', ';' },
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries)
            .Select(ParseColor)
            .ToArray();

        if (colors.Length == 0)
            throw new InvalidOperationException(
                "Палитра не может быть пустой.");

        return colors;
    }

    private static Color ParseColor(string value)
    {
        if (value.StartsWith('#') && value.Length == 7)
            return ColorTranslator.FromHtml(value);

        return Color.FromName(value) is { IsKnownColor: true } known
            ? known
            : throw new InvalidOperationException(
                $"Неизвестный цвет: {value}");
    }
}