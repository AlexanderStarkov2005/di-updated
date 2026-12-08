namespace TagsCloud.Application.Abstractions;

public interface IWordPreprocessor
{
    IEnumerable<string> Process(IEnumerable<string> words);
}
