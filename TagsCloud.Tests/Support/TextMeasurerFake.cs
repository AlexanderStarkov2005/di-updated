using System.Drawing;
using FakeItEasy;
using TagsCloud.Application.Abstractions;
 
namespace TagsCloud.Tests.Support;

public static class TextMeasurerFake
{
    public static ITextMeasurer Create(
        Func<int, int>? fontSizeByFrequency = null,
        Func<string, int, Size>? measure = null)
    {
        fontSizeByFrequency ??= frequency => frequency * 10;
        measure ??= (text, fontSize) => new Size(text.Length * fontSize, fontSize);
 
        var measurer = A.Fake<ITextMeasurer>();
        
        A.CallTo(() => measurer.GetFontSize(A<int>._, A<int>._, A<int>._, A<int>._, A<int>._))
            .ReturnsLazily(call => fontSizeByFrequency(call.GetArgument<int>(0)));
        
        A.CallTo(() => measurer.Measure(A<string>._, A<int>._, A<string>._))
            .ReturnsLazily(call => measure(call.GetArgument<string>(0)!, call.GetArgument<int>(1)));
 
        return measurer;
    }
}