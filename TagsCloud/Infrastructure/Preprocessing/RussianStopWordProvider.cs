using System.Collections.Frozen;
using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.Preprocessing;

public sealed class RussianStopWordProvider : IBoringWordProvider
{
    private static readonly FrozenSet<string> BoringWords = new[]
    {
        "и", "в", "во", "не", "что", "он", "на", "я", "с", "со", "как", "а", "то", "все", "она",
        "так", "его", "но", "да", "ты", "к", "у", "же", "вы", "за", "бы", "по", "только", "ее",
        "мне", "было", "вот", "от", "меня", "еще", "нет", "о", "из", "ему", "теперь", "когда",
        "даже", "ну", "ли", "если", "уже", "или", "ни", "быть", "был", "него", "до", "вас", "там",
        "потом", "себя", "ничего", "они", "где", "есть", "мы", "без", "для", "под", "над", "кто", "её"
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    public IReadOnlySet<string> GetBoringWords() => BoringWords;
}
