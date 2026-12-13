namespace TagsCloud.Domain;

public sealed record CloudSettings(ImageSettings Image, IReadOnlyList<Color> Palette);