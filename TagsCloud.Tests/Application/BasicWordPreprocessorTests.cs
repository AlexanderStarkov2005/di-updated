using System.Globalization;
using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Application.Abstractions;
using TagsCloud.Application.Services;

namespace TagsCloud.Tests.Application;

[TestFixture]
public class BasicWordPreprocessorTests
{
    private static BasicWordPreprocessor Create(params string[] boringWords)
    {
        var provider = A.Fake<IBoringWordProvider>();
        A.CallTo(() => provider.GetBoringWords()).Returns(new HashSet<string>(boringWords));
        return new BasicWordPreprocessor(provider);
    }

    [TestCase("Hello, WORLD!", new[] { "hello", "world" })]
    [TestCase("кто-то", new[] { "кто", "то" })]
    [TestCase("abc123def", new[] { "abc", "def" })]
    [TestCase("don't 'quoted'", new[] { "don't", "quoted" })]
    [TestCase("2024 !!! ---", new string[0])]
    public void NormalizeAndFilter_SplitsTextIntoLowercaseWords(string line, string[] expected)
    {
        var result = Create().NormalizeAndFilter(new[] { line });

        result.Should().Equal(expected,
            $"из строки «{line}» должны получиться только слова из букв (дефис, цифры и пунктуация - разделители; апостроф внутри слова сохраняется)");
    }

    [Test]
    public void NormalizeAndFilter_RemovesBoringWordsAfterNormalization()
    {
        var result = Create("и", "в").NormalizeAndFilter(new[] { "И дом в лесу" });

        result.Should().Equal(new[] { "дом", "лесу" }, "скучные слова нужно отбрасывать после приведения к нижнему регистру (в том числе «И»)");
    }
    
    [Test]
    public void NormalizeAndFilter_LowersCaseAndTrimsWhitespace()
    {
        var result = Create().NormalizeAndFilter(new[] { "  ПрИвЕт\t" });
        
        result.Should().Equal(new[] { "привет" }, "слово должно стать строчным и без пробелов по краям");
    }

    [Test]
    public void NormalizeAndFilter_DoesNotDependOnCurrentCulture()
    {
        var original = CultureInfo.CurrentCulture;
        var result = Create().NormalizeAndFilter(new[] { "TITLE" });
        
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            result.Should().Equal(new[] { "title" }, "приведение к нижнему регистру не должно зависеть от культуры системы");
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
