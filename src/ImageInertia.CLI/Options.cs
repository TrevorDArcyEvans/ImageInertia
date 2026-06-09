namespace ImageInertia.CLI;

using CommandLine;

internal sealed class Options
{
  [Value(index: 0, Required = true, HelpText = "Path to 1st image file")]
  public string Image1FilePath { get; set; }

  [Value(index: 0, Required = true, HelpText = "Path to 2nd image file")]
  public string Image2FilePath { get; set; }
}
