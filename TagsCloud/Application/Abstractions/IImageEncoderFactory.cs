namespace TagsCloud.Application.Abstractions;

public interface IImageEncoderFactory
{
    IImageEncoder Create(string formatName);
}
