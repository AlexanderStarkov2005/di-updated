using System.IO.Compression;
using System.Xml.Linq;
using TagsCloud.Application.Abstractions;

namespace TagsCloud.Infrastructure.WordSource;

public sealed class DocxWordSource : IWordSource
{
    public IEnumerable<string> ReadWords(string path)
    {
        throw new NotImplementedException();
    }
}
