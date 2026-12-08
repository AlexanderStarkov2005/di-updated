using System.Drawing;
using Autofac;
using TagsCloud.Application.Abstractions;
using TagsCloud.Application.Services;
using TagsCloud.Domain;
using TagsCloud.Infrastructure.Layout;
using TagsCloud.Infrastructure.Preprocessing;
using TagsCloud.Infrastructure.Rendering;
using TagsCloud.Infrastructure.WordSource;

var builder = new ContainerBuilder();
builder.RegisterType<TextFileWordSource>().As<IWordSource>().SingleInstance();
builder.RegisterType<RussianStopWordProvider>().As<IStopWordProvider>().SingleInstance();
builder.RegisterType<BasicWordPreprocessor>().As<IWordPreprocessor>().SingleInstance();
builder.RegisterType<ToLowerWordNormalizer>().As<IWordNormalizer>().SingleInstance();
builder.RegisterType<CircularSpiralTagLayout>().As<ITagLayout>().SingleInstance();
builder.RegisterType<PngImageEncoder>().As<IImageEncoder>().SingleInstance();
builder.RegisterType<BasicCloudRenderer>().As<ICloudRenderer>().SingleInstance();
builder.RegisterType<WordFrequencyCounter>().SingleInstance();
builder.RegisterType<TagCloudGenerator>().SingleInstance();

using var container = builder.Build();
var generator = container.Resolve<TagCloudGenerator>();
var input = args.ElementAtOrDefault(0) ?? "words.txt";
var output = args.ElementAtOrDefault(1) ?? "cloud.png";
var options = new CloudOptions(
    new Size(1200, 800), "Arial", 12, 64, Color.White,
    new[] { Color.DarkSlateBlue, Color.IndianRed, Color.Teal, Color.DarkGoldenrod });

generator.Generate(input, output, options);
Console.WriteLine($"Saved {Path.GetFullPath(output)}");
