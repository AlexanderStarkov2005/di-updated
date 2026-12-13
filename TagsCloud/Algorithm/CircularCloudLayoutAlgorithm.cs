using TagsCloud.Application.Abstractions;
using TagsCloud.Algorithm.TagCloudVisualization;

namespace TagsCloud.Algorithm;

public sealed class CircularCloudLayoutAlgorithm : ICloudLayoutAlgorithm
{
    public IReadOnlyList<Rectangle> Arrange(IEnumerable<Size> sizes)
    {
        var layouter = new CircularCloudLayouter(Point.Empty);
        return sizes.Select(layouter.PutNextRectangle).ToArray();
    }
}
