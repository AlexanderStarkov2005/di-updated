using TagsCloud.Application.Abstractions;

namespace TagsCloud.Application.Services;

public class ToLowerWordNormalizer : IWordNormalizer
{
    public string Normalize(string word) 
        => word.Trim().ToLowerInvariant();
}