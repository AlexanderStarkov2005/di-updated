using System.Drawing;
using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using TagsCloud.Application.Abstractions;
using TagsCloud.Application.Services;
using TagsCloud.Domain;
using TagsCloud.Infrastructure.Layout;
using TagsCloud.Infrastructure.Rendering;
using TagsCloud.Infrastructure.WordSource;
using TagsCloud.Tests.Support;

namespace TagsCloud.Tests.Application;

[TestFixture]
public class TagCloudGeneratorTests
{
    private readonly CloudSettings settings = TestSettings.Create();
    private readonly string[] lines = { "Дом сад", "дом" };
    private readonly IEnumerable<string> processedWords = new[] { "дом", "сад", "дом" };
    private readonly Tag[] tags = { new("дом", 2), new("сад", 1) };
    private readonly PlacedTag[] placedTags = { TestSettings.Placed("дом", 2), TestSettings.Placed("сад", 1) };

    private IWordSource source = null!;
    private IWordPreprocessor preprocessor = null!;
    private ICloudRenderer renderer = null!;
    private IImageEncoder encoder = null!;
    private Bitmap bitmap = null!;
    private TagCloudGenerator generator = null!;

    [SetUp]
    public void SetUp()
    {
        bitmap = new Bitmap(10, 10);

        source = A.Fake<IWordSource>();
        A.CallTo(() => source.Extension).Returns(".txt");
        A.CallTo(() => source.ReadWords("in.txt")).Returns(lines);

        preprocessor = A.Fake<IWordPreprocessor>();
        A.CallTo(() => preprocessor.NormalizeAndFilter(lines)).Returns(processedWords);

        var counter = A.Fake<IWordFrequencyCounter>();
        A.CallTo(() => counter.Count(processedWords)).Returns(tags);

        var layout = A.Fake<ITagLayout>();
        A.CallTo(() => layout.Name).Returns("circular");
        A.CallTo(() => layout.Arrange(tags, settings)).Returns(placedTags);

        renderer = A.Fake<ICloudRenderer>();
        A.CallTo(() => renderer.Render(placedTags, settings)).Returns(bitmap);

        encoder = A.Fake<IImageEncoder>();
        A.CallTo(() => encoder.FormatExtension).Returns(".png");
        A.CallTo(() => encoder.SaveToPath(bitmap, "out.png")).Returns(@"C:\saved\out.png");

        generator = new TagCloudGenerator(
            new WordSourceProvider(new[] { source }),
            preprocessor,
            counter,
            new TagLayoutProvider(new[] { layout }),
            renderer,
            new ImageEncoderProvider(new[] { encoder }));
    }

    [TearDown]
    public void TearDown() => bitmap.Dispose();

    private GenerationRequest Request(string input = "in.txt", string algorithm = "circular") =>
        TestSettings.Request(input, "out.png", algorithm, ".png", settings);

    [Test]
    public void Generate_RunsAllStages_ReturnsSavedPathAndTagCount_AndDisposesBitmap()
    {
        var result = generator.Generate(Request());

        result.Should().Be(new GenerationResult(@"C:\saved\out.png", 2),
            "результатом должен быть путь, который вернул кодировщик, и количество уникальных тегов (2)");
        A.CallTo(() => encoder.SaveToPath(bitmap, "out.png")).MustHaveHappenedOnceExactly();
        Action useDisposed = () => _ = bitmap.Width;
        useDisposed.Should().Throw<Exception>("после сохранения битмап должен быть освобождён (Dispose)");
    }
    

    [Test]
    public void Generate_UnknownAlgorithm_FailsBeforeRendering()
    {
        Action act = () => generator.Generate(Request(algorithm: "zigzag"));

        act.Should().Throw<NotSupportedException>("алгоритма «zigzag» не существует");
        A.CallTo(() => renderer.Render(A<IReadOnlyList<PlacedTag>>._, A<CloudSettings>._)).MustNotHaveHappened();
    }
}
