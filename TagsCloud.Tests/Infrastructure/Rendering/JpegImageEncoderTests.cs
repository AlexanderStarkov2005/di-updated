using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Infrastructure.Rendering;
using TagsCloud.Tests.Support;

namespace TagsCloud.Tests.Infrastructure.Rendering;

[TestFixture]
public class JpegImageEncoderTests
{
    [Test]
    public void SaveToPath_WritesValidJpeg_ForcesExtension_AndCreatesDirectories()
    {
        using var temp = new TempDirectory();
        using var bitmap = new Bitmap(20, 10);

        var saved = new JpegImageEncoder().SaveToPath(bitmap, temp.PathOf("a", "b", "picture.png"));

        File.Exists(saved).Should().BeTrue("изображение должно быть сохранено");
        saved.Should().Be(temp.PathOf("a", "b", "picture.jpg"), "расширение должно быть принудительно заменено на .jpg, а папки созданы");
        File.ReadAllBytes(saved).Take(3).Should().Equal(new byte[] { 0xFF, 0xD8, 0xFF }, "файл должен начинаться с сигнатуры JPEG");
    }
}
