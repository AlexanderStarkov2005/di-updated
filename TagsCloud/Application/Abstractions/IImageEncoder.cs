namespace TagsCloud.Application.Abstractions;

public interface IImageEncoder
{
    string FormatExtension { get; }
    string SaveToPath(Bitmap bitmap, string path);
}
