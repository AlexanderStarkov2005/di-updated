using System.Drawing;

namespace TagsCloud.Domain;

public sealed record CloudOptions(
    Size ImageSize,
    string FontFamily,
    int MinFontSize,
    int MaxFontSize,
    Color BackgroundColor,
    IReadOnlyList<Color> Palette);
