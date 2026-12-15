namespace TagsCloud.Application.Abstractions;

public interface ITextMeasurer
{
    int GetFontSize(int frequency, int min, int max, int maxFontSize, int minFontSize);
    Size Measure(string text, int fontSize, string family);
}