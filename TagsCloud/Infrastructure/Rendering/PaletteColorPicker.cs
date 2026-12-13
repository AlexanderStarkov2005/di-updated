using System.Drawing;
using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Rendering;

public sealed class PaletteColorPicker : IColorPicker
{
    public Color Pick(int index, CloudSettings settings) => settings.Palette.Count == 0
        ? Color.Black
        : settings.Palette[index % settings.Palette.Count];
}
