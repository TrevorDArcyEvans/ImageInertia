namespace ImageInertia.CLI;

using CommandLine;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using static API.ImageDecomposition;
using static API.GeometricProperties;

public class Program
{
  public static async Task Main(string[] args)
  {
    var result = await Parser.Default.ParseArguments<Options>(args)
      .WithParsedAsync(Run);
    await result.WithNotParsedAsync(HandleParseError);
  }

  private static async Task Run(Options opt)
  {
    using var input1 = await Image.LoadAsync<Rgba32>(opt.Image1FilePath);
    var data1 = GetGrayscaleDate(input1);
    var centroid1 = GetCentroid(data1);
    var secondMOA1 = GetSecondMoments(centroid1, data1);
    var Ixy1 = secondMOA1.X + secondMOA1.Y;

    using var input2 = await Image.LoadAsync<Rgba32>(opt.Image2FilePath);
    var data2 = GetGrayscaleDate(input2);
    var centroid2 = GetCentroid(data2);
    var secondMOA2 = GetSecondMoments(centroid2, data2);
    var Ixy2 = secondMOA2.X + secondMOA2.Y;

    var similarity = Math.Abs((1 - Math.Abs(Ixy1 - Ixy2) / Math.Max(Ixy1, Ixy2)));

    Console.WriteLine($"File:  {opt.Image1FilePath}");
    Console.WriteLine($"  Centroid:  [{centroid1.X:F0}, {centroid1.Y:F0}]");
    Console.WriteLine($"  Ix      :  {secondMOA1.X:F0}");
    Console.WriteLine($"  Iy      :  {secondMOA1.Y:F0}");
    Console.WriteLine($"  Ixy     :  {secondMOA1.Z:F0}");
    Console.WriteLine($"  Ix+y    :  {Ixy1:F0}");
    Console.WriteLine($"File:  {opt.Image2FilePath}");
    Console.WriteLine($"  Centroid:  [{centroid2.X:F0}, {centroid2.Y:F0}]");
    Console.WriteLine($"  Ix      :  {secondMOA2.X:F0}");
    Console.WriteLine($"  Iy      :  {secondMOA2.Y:F0}");
    Console.WriteLine($"  Ixy     :  {secondMOA2.Z:F0}");
    Console.WriteLine($"  Ix+y    :  {Ixy2:F0}");
    Console.WriteLine($"Similarity = {similarity * 100:F1}%");
  }

  private static Task HandleParseError(IEnumerable<Error> errs)
  {
    if (errs.IsVersion())
    {
      Console.WriteLine("Version Request");
      return Task.CompletedTask;
    }

    if (errs.IsHelp())
    {
      Console.WriteLine("Help Request");
      return Task.CompletedTask;
      ;
    }

    Console.WriteLine("Parser Fail");
    return Task.CompletedTask;
  }
}
