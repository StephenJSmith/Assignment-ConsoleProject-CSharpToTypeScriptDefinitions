namespace CSharpToTS;

public class LineConverter
{
  public const string PublicClass = "public class";
  public const string GetSet = "{ get; set; }";
  public const string ExportInterface = "export interface";
  public const string OpenBrace = "{";
  public const string CloseBrace = "}";
  public const string StringType = "string";
  public const string NullableStringType = "string?";
  public const string IntType = "int";
  public const string NullableIntType = "int?";
  public const string LongType = "long";
  public const string NullableLongType = "long?";
  public const string NumberType = "number";
  public const string NullableSymbol = "?";
  public const string ArraySymbol = "[]";
  public const string ListTypeStart = "List<";
  public const string ListTypeEnd = ">";
  public const string TabSpacing = "    ";
  public static string[] NullableTypes = [NullableStringType, NullableIntType, NullableLongType];

  public static string Convert(string csLine)
  {
    if (!IsConvertibleLine(csLine)) return string.Empty;

    var tsLine = string.Empty;
    var tsName = string.Empty;

    if (IsClassLine(csLine))
    {
      tsName = GetCasedName(csLine);
      tsLine = $"{ExportInterface} {tsName} {OpenBrace}";

      return tsLine;
    }

    if (IsPropertyLine(csLine))
    {
      var dotnetType = GetDotNetType(csLine);
      var isNullableType = IsNullableType(dotnetType);
      tsName = isNullableType
        ? GetCasedName(csLine) + NullableSymbol
        : GetCasedName(csLine);
      var tsType = GetTypeScriptType(dotnetType);

      tsLine = $"{TabSpacing}{tsName}: {tsType};";

      return tsLine;
    }

    return string.Empty;
  }

  public static bool IsConvertibleLine(string line)
  {
    var isConvertible = IsClassLine(line) || IsPropertyLine(line);

    return isConvertible;
  }

  public static string GetCasedName(string line)
  {
    var tokens = line.Split(" ");
    if (tokens.Length < 3) return string.Empty;

    var name = tokens[2];
    if (!IsClassLine(line))
    {
      name = ToCamelCase(name);
    }

    return name;
  }

  public static string GetDotNetType(string line)
  {
    if (!IsPropertyLine(line)) return string.Empty;

    var tokens = line.Split(" ");
    if (tokens.Length < 2) return string.Empty;

    var dotnetType = tokens[1];

    return dotnetType;
  }

  public static string GetTypeScriptType(string inputType)
  {
    if (string.IsNullOrWhiteSpace(inputType)) return string.Empty;

    var isList = IsList(inputType);
    var dotnetType = isList
      ? GetListType(inputType)
      : inputType;
    string? tsType = dotnetType switch
    {
      StringType or NullableStringType => StringType,
      IntType or NullableIntType => NumberType,
      LongType or NullableLongType => NumberType,
      _ => dotnetType,
    };
    
    return isList
      ? tsType + ArraySymbol
      : tsType;
  }

  public static bool IsClassLine(string line)
  {
    if (string.IsNullOrEmpty(line)) return false;

    var isClassLine = line.Trim().StartsWith(PublicClass);

    return isClassLine;
  }
  
  public static bool IsPropertyLine(string line)
  {
    if (string.IsNullOrWhiteSpace(line)) return false;

    var isPropertyLine = line.Trim().EndsWith(GetSet);

    return isPropertyLine;
  }

  public static bool IsNullableType(string dotnetType)
  {
    var isNullableType = NullableTypes.Contains(dotnetType);

    return isNullableType;
  }

  public static bool IsList(string dotnetType)
  {
    var isList = dotnetType.StartsWith(ListTypeStart)
      && dotnetType.EndsWith(ListTypeEnd);

    return isList;
  }

  public static string GetListType(string dotnetType)
  {
    if (!IsList(dotnetType)) return string.Empty;

    var listType = dotnetType
      .Replace(ListTypeStart, string.Empty)
      .Replace(ListTypeEnd, string.Empty);

    return listType;
  }

  public static string ToCamelCase(string input)
  {
    if (string.IsNullOrWhiteSpace(input)) return string.Empty;

    var pascalCase = input.Trim();

    var char0 = char.ToLowerInvariant(pascalCase[0]);
    if (pascalCase.Length == 1) return char0.ToString();

    var camelCase = char0 + pascalCase[1..];

    return camelCase;
  }
}
