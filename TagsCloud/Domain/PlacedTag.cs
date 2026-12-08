using System.Drawing;

namespace TagsCloud.Domain;

public sealed record PlacedTag(Tag Tag, Rectangle Bounds, int FontSize, Color Color);
