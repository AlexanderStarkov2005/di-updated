using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Infrastructure.Rendering;
using TagsCloud.Tests.Support;

namespace TagsCloud.Tests.Infrastructure.Rendering;

[TestFixture]
public class PngImageEncoderTests
{
    [Test]
    public void SaveToPath_WritesValidPng_ForcesExtension_AndCreatesDirectories()
    {
        using var temp = new TempDirectory();
        using var bitmap = new Bitmap(20, 10);

        var saved = new PngImageEncoder().SaveToPath(bitmap, temp.PathOf("a", "b", "picture.jpg"));
        
        File.Exists(saved).Should().BeTrue("изображение должно быть сохранено");
        saved.Should().Be(temp.PathOf("a", "b", "picture.png"), "расширение должно быть принудительно заменено на .png, а папки созданы");
    }
}
