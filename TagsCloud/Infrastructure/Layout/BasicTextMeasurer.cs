using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Layout;

public class BasicTextMeasurer : ITextMeasurer
{
    private const int HorizontalPadding = 2;
    private const int VerticalPadding = 2;
    
    public int GetFontSize(int frequency, int min, int max, int maxFontSize, int minFontSize) => max == min
        ? maxFontSize
        : minFontSize + (int)Math.Round(
            (frequency - min) / (double)(max - min)
            * (maxFontSize - minFontSize));

    public Size Measure(string text, int fontSize, string family)
    {
        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        using var font = new Font(family, fontSize);
        var size = graphics.MeasureString(text, font);
        return new Size((int)Math.Ceiling(size.Width) + HorizontalPadding * 2, (int)Math.Ceiling(size.Height)+ VerticalPadding * 2);
    }
}