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
    public void Render_CloudLargerThanImage_GrowsImageToFitCloudWithPadding()
    {
        var settings = TestSettings.Create(width: 300, height: 200, padding: 10);
        var tags = new[] { TestSettings.Placed("x", bounds: new Rectangle(0, 0, 1000, 50)) };

        using var bitmap = renderer.Render(tags, settings);

        bitmap.Size.Should().Be(new Size(1020, 200),
            "облако шире картинки: ширина = 1000 + 2·10 (отступы), а высоты хватает, поэтому она остаётся 200");
    }
}
