using System.Text;

namespace TagsCloud.Tests.Support;

public sealed class TempDirectory : IDisposable
{
    public string Root { get; } = Path.Combine(
        Path.GetTempPath(), "TagsCloudTests_" + Guid.NewGuid().ToString("N"));

    public TempDirectory() => Directory.CreateDirectory(Root);

    public string PathOf(params string[] parts) =>
        Path.Combine(new[] { Root }.Concat(parts).ToArray());

    public string WriteText(string fileName, string content)
    {
        var path = PathOf(fileName);
        File.WriteAllText(path, content, new UTF8Encoding(false));
        return path;
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(Root, recursive: true);
        }
        catch (IOException)
        {

        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
