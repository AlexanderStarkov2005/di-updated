using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Application.Abstractions;
using TagsCloud.Infrastructure.Rendering;

namespace TagsCloud.Tests.Infrastructure.Rendering;

[TestFixture]
public class ImageEncoderProviderTests
{
    private readonly PngImageEncoder png = new();
    private readonly JpegImageEncoder jpeg = new();

    [TestCase("jpeg")]
    [TestCase("jpg")]
    [TestCase(".JPG")]
    public void Get_Jpeg_AcceptsBothSpellingsDotAndCase(string format)
    {
        var provider = new ImageEncoderProvider(new IImageEncoder[] { png, jpeg });

        provider.Get(format).Should().BeSameAs(jpeg, $"формат «{format}» - это JPEG (jpg и jpeg равноправны, точка и регистр не важны)");
    }
}
