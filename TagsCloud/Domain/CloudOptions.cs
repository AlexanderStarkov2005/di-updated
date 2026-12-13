using System.Drawing;

namespace TagsCloud.Domain;

public sealed record ImageSettings(Size Size, string FontFamily, int MinFontSize, int MaxFontSize, Color BackgroundColor, int Padding);
public sealed record CloudSettings(ImageSettings Image, IReadOnlyList<Color> Palette);
