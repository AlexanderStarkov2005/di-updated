namespace TagsCloud.Application.Abstractions;

public interface IImageEncoder
{
    string FormatName { get; }
    string SaveToPath(Bitmap bitmap, string path);
}
