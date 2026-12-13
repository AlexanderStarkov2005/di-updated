namespace TagsCloud.Domain;

public sealed record ImageSettings(Size Size, string FontFamily, int MinFontSize, int MaxFontSize, Color BackgroundColor, int Padding);