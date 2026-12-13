namespace TagsCloud.Domain;

public sealed record GenerationRequest(SourceSettings Source, string OutputPath, string AlgorithmName, string ImageFormatName, CloudSettings Settings);
