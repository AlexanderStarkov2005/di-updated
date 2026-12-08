using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Preprocessing;

public sealed class RussianStopWordProvider : IStopWordProvider
{
    private static readonly IReadOnlySet<string> Words = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "и", "в", "во", "не", "что", "он", "на", "я", "с", "со", "как", "а", "то", "все", "она",
        "так", "его", "но", "да", "ты", "к", "у", "же", "вы", "за", "бы", "по", "только", "ее",
        "мне", "было", "вот", "от", "меня", "еще", "нет", "о", "из", "ему", "теперь", "когда",
        "даже", "ну", "ли", "если", "уже", "или", "ни", "быть", "был", "него", "до", "вас", "там",
        "потом", "себя", "ничего", "они", "где", "есть"
    };

    public IReadOnlySet<string> GetWords() => Words;
}
