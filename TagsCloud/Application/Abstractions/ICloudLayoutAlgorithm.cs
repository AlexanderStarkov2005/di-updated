namespace TagsCloud.Application.Abstractions;

public interface ICloudLayoutAlgorithm
{
    IReadOnlyList<Rectangle> Arrange(IEnumerable<Size> sizes);
}
