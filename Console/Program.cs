using CSharpToTS;

namespace CSharpToTSConsole;


internal class Program
{
  static void Main(string[] args)
  {
    if (args.Length == 0)
    {
      Console.WriteLine("No C# class definition provided");

      return;
    }

    var csFile = args[0];
    var tsFile = ToTypeScriptConverter.Convert(csFile);

    Console.WriteLine(tsFile);
  }
}

