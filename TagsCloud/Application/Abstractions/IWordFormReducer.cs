namespace TagsCloud.Application.Abstractions;

public interface IWordFormReducer
{
    string ConvertToInitialForm(string word);
}
