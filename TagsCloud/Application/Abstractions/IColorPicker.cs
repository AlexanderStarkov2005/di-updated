using System.Drawing;
using TagsCloud.Domain;

namespace TagsCloud.Application.Abstractions;

public interface IColorPicker
{
    Color Pick(int index, CloudSettings settings);
}
