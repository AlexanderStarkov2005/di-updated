using TagsCloud.Application.Abstractions;
using TagsCloud.Domain;

namespace TagsCloud.Infrastructure.Layout;

public sealed class CircularSpiralTagLayout(ICloudLayoutAlgorithm circularLayouter, IColorPicker colorPicker, ITextMeasurer textMeasurer) : ITagLayout
{
    public string Name => "circular";
    
    public IReadOnlyList<PlacedTag> Arrange(IReadOnlyList<Tag> tags, CloudSettings settings)
    {
        var orderedTags = tags
            .OrderByDescending(tag => tag.Frequency)
            .ToArray();
        if (orderedTags.Length == 0) 
            return Array.Empty<PlacedTag>();
        
        var min = orderedTags.Select(tag => tag.Frequency).Min();
        var max = orderedTags.Select(tag => tag.Frequency).Max();
        
        var sizes = orderedTags.Select(tag => 
            textMeasurer.Measure(
                tag.Text, textMeasurer.GetFontSize(
                    tag.Frequency, min, max, settings.Image.MaxFontSize, settings.Image.MinFontSize), settings.Image.FontFamily)).ToArray();
        var rectangles = circularLayouter.Arrange(sizes);
        return orderedTags.Select((tag, i) => new PlacedTag(tag, rectangles[i], textMeasurer.GetFontSize(tag.Frequency, min, max, settings.Image.MaxFontSize, settings.Image.MinFontSize), colorPicker.Pick(i, settings))).ToArray();
    }

}
