namespace CSharpToTS;

public class ToTypeScriptConverter
{
  public const string CrLf = "\n";  // "\r\n";

  public static string Convert(string csFile)
  {
    if (string.IsNullOrWhiteSpace(csFile)) return string.Empty;

    var tsLines = ToTrimmedList(csFile)
      .Select(x => LineConverter.Convert(x))
      .Where(x => x != string.Empty)
      .ToList();

    var exportInterfaceIndex = tsLines
      .Skip(1)
      .ToList()
      .FindIndex(x =>
      x.StartsWith(LineConverter.ExportInterface));
    if (exportInterfaceIndex > 0)
    {
      tsLines.Insert(exportInterfaceIndex + 1, LineConverter.CloseBrace);
    }

    var tsFile = string.Join(CrLf, tsLines)
      + CrLf + LineConverter.CloseBrace;

    return tsFile;
  }

  public static List<string> ToTrimmedList(string csFile)
  {
    if (string.IsNullOrWhiteSpace(csFile)) return [];

    var lines = csFile
      .Split(CrLf)
      .Select(x => x.Trim())
      .ToList();

    return lines;
  }
}
