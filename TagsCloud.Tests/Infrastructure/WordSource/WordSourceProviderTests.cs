using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Application.Abstractions;
using TagsCloud.Infrastructure.WordSource;

namespace TagsCloud.Tests.Infrastructure.WordSource;

[TestFixture]
public class WordSourceProviderTests
{
    [Test]
    public void Get_ChoosesSourceByExtensionIgnoringCase_AndRejectsUnknownExtension()
    {
        var txt = A.Fake<IWordSource>();
        A.CallTo(() => txt.Extension).Returns(".txt");
        var provider = new WordSourceProvider(new[] { txt });

        provider.Get("WORDS.TXT").Should().BeSameAs(txt, "расширение файла нужно сравнивать без учёта регистра");

        Action act = () => provider.Get("words.pdf");
        act.Should().Throw<NotSupportedException>("формат .pdf не поддерживается").WithMessage("*.pdf*");
    }
}
