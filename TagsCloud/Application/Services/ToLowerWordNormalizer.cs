using TagsCloud.Application.Abstractions;

namespace TagsCloud.Application.Services;

public sealed class ToLowerWordNormalizer : IWordNormalizer
{
    public string ConvertToLowercase(string word) => word.Trim().ToLowerInvariant();
}
