using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Infrastructure.Rendering;
using TagsCloud.Tests.Support;

namespace TagsCloud.Tests.Infrastructure.Rendering;

[TestFixture]
public class BasicCloudRendererTests
{
    private readonly BasicCloudRenderer renderer = new();

    [Test]
    public void Render_CloudLargerThanImage_ThrowsException()
    {
        var settings = TestSettings.Create(width: 300, height: 200, padding: 10);
        var tags = new[] { TestSettings.Placed("x", bounds: new Rectangle(0, 0, 1000, 50)) };

        Action act = () => renderer.Render(tags, settings);

        act.Should().Throw<ArgumentException>("превышение облаком заданного размера выбрасывает исключение с превышенными величинами").WithMessage("Size of the cloud is bigger than the one you set, width exceeding: 720");
    }
}
