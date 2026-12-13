using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Preprocessing;

/// <summary>Явная заглушка для точки подключения морфологического анализатора.</summary>
public sealed class IdentityWordFormReducer : IWordFormReducer
{
    public string ConvertToInitialForm(string word) => word;
}

/// <summary>Разрешает все части речи, пока клиент не настроит фильтр.</summary>
public sealed class AnyPartOfSpeechSelector : IPartOfSpeechSelector
{
    public bool IsAllowed(string word) => true;
}
