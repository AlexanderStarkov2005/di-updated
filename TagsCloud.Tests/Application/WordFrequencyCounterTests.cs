using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Application.Services;
using TagsCloud.Domain;

namespace TagsCloud.Tests.Application;

[TestFixture]
public class WordFrequencyCounterTests
{
    private readonly WordFrequencyCounter counter = new();

    [Test]
    public void Count_SortsByFrequencyDescending_ThenAlphabetically()
    {
        var tags = counter.Count(new[] { "бананы", "дом", "арбуз", "дом", "бананы", "арбуз", "сад" });

        tags.Should().Equal(new[] { new Tag("арбуз", 2), new Tag("бананы", 2), new Tag("дом", 2), new Tag("сад", 1) },
            "теги должны идти по убыванию частоты, а при равной частоте — по алфавиту");
    }

    [Test]
    public void Count_GroupsWordsIgnoringCase_KeepingFirstSpelling()
    {
        var tags = counter.Count(new[] { "Дом", "дом", "ДОМ", "сад" });

        tags.Should().Equal(new[] { new Tag("Дом", 3), new Tag("сад", 1) },
            "«Дом», «дом» и «ДОМ» - одно и то же слово, в облаке оно должно встречаться один раз с суммарной частотой");
    }
}
