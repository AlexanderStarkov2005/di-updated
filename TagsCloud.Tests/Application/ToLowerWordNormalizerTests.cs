using System.Globalization;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Application.Services;

namespace TagsCloud.Tests.Application;

[TestFixture]
public class ToLowerWordNormalizerTests
{
    private readonly ToLowerWordNormalizer normalizer = new();

    [Test]
    public void ConvertToLowercase_LowersCaseAndTrimsWhitespace()
    {
        normalizer.ConvertToLowercase("  ПрИвЕт\t").Should().Be("привет", "слово должно стать строчным и без пробелов по краям");
    }

    [Test]
    public void ConvertToLowercase_DoesNotDependOnCurrentCulture()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            normalizer.ConvertToLowercase("TITLE").Should().Be("title", "приведение к нижнему регистру не должно зависеть от культуры системы");
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
