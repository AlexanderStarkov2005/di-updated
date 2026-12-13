namespace TagsCloud.Application.Abstractions;

public interface IPartOfSpeechSelector
{
    bool IsAllowed(string word);
}
