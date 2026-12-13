namespace TagsCloud.Application.Abstractions;

public interface IWordPreprocessor
{
    IEnumerable<string> NormalizeAndFilter(IEnumerable<string> words);
}
