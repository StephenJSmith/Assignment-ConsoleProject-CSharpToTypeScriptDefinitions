using CSharpToTS;

namespace CSharpToTSTests;

public class LineConverterTests
{
  [Fact]
  public void Convert_PublicClassLine_ReturnsExportInterfaceLine()
  {
    // Arrange
    var test = "public class PersonDto";
    var expected = "export interface PersonDto {";

    // Act
    var actual = LineConverter.Convert(test);

    // Assert
    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("public class ProductDto", true)]
  [InlineData("public string Name { get; set; }", true)]
  [InlineData("public List<Address> Addresses { get; set; }", true)]
  [InlineData("  ", false)]
  [InlineData("public string Name", false)]
  public void IsConvertibleLine_ReturnsTrueForIsConvertibleLine(string test, bool expected)
  {
    var actual = LineConverter.IsConvertibleLine(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("public class ProductDto", true)]
  [InlineData("  public class ProductDto", true)]
  [InlineData(" ", false)]
  [InlineData("public string Name { get; set; }", false)]
  [InlineData("public string Name", false)]
  [InlineData("public List<Address> Addresses { get; set; }", false)]
  public void IsClassLine_ReturnsTrueForClassLine(string test, bool expected)
  {
    var actual = LineConverter.IsClassLine(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("public string Name { get; set; }", true)]
  [InlineData("public string Name", false)]
  [InlineData("public List<Address> Addresses { get; set; }", true)]
  [InlineData("public class ProductDto", false)]
  public void IsPropertyLine_ReturnsTrueForPropertyLine(string test, bool expected)
  {
    var actual = LineConverter.IsPropertyLine(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("", "")]
  [InlineData("  ", "")]
  [InlineData("A", "a")]
  [InlineData("Name", "name")]
  [InlineData("DriverLicenceNumber", "driverLicenceNumber")]
  public void ToCamelCase_ReturnCamelCasedName(string test, string expected)
  {
    var actual = LineConverter.ToCamelCase(test);

    Assert.Equal(expected, actual);
  }

  [Fact]
  public void GetCasedName_ClassName_ReturnsPascalCasedName()
  {
    var test = "public class ProductDto";
    var expected = "ProductDto";

    var actual = LineConverter.GetCasedName(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("public string Name", "name")]
  public void GetCasedName_NonClassName_ReturnsCamelCasedName(string test, string expected)
  {
    var actual = LineConverter.GetCasedName(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("public string Name { get; set; }", "string")]
  public void GetDotNetType_ReturnsDotNetType(string test, string expected)
  {
    var actual = LineConverter.GetDotNetType(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData(" ", "")]
  [InlineData("string", "string")]
  [InlineData("string?", "string")]
  [InlineData("int", "number")]
  [InlineData("int?", "number")]
  [InlineData("long", "number")]
  [InlineData("long?", "number")]
  [InlineData("Address", "Address")]
  [InlineData("List<string>", "string[]")]
  [InlineData("List<string?>", "string[]")]
  [InlineData("List<int>", "number[]")]
  [InlineData("List<int?>", "number[]")]
  [InlineData("List<long>", "number[]")]
  [InlineData("List<long?>", "number[]")]
  [InlineData("List<Address>", "Address[]")]
  public void GetTypeScriptType_ReturnsTypeScriptType(string test, string expected)
  {
    var actual = LineConverter.GetTypeScriptType(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("{", "")]
  [InlineData("}", "")]
  public void Convert_OpenAndClosedBraces_ReturnsEmptyString(string test, string expected)
  {
    var actual = LineConverter.Convert(test);

    Assert.Equal(expected, actual);
  }

  [Fact]
  public void Convert_StringProperty_ReturnsTabSpacedStringProperty()
  {
    var test = "public string Name { get; set; }";
    var expected = "    name: string;";

    var actual = LineConverter.Convert(test);

    Assert.Equal(expected, actual);
  }

  [Fact]
  public void Convert_IntProperty_ReturnsTabSpacedNumberProperty()
  {
    var test = "public int Age { get; set; }";
    var expected = "    age: number;";

    var actual = LineConverter.Convert(test);

    Assert.Equal(expected, actual);
  }

  [Fact]
  public void Convert_LongProperty_ReturnsTabSpacedNumberProperty()
  {
    var test = "public long Ticks { get; set; }";
    var expected = "    ticks: number;";

    var actual = LineConverter.Convert(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("string?", true)]
  [InlineData("int?", true)]
  [InlineData("long?", true)]
  [InlineData("string", false)]
  [InlineData("int", false)]
  [InlineData("long", false)]
  [InlineData("class", false)]
  [InlineData("", false)]
  public void IsNullableType_ReturnsTrueForNullableType(string test, bool expected)
  {
    var actual = LineConverter.IsNullableType(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("List<Address>", true)]
  [InlineData("Address", false)]
  [InlineData("List<Address", false)]
  public void IsList_ReturnsTrueForListType(string test, bool expected)
  {
    var actual = LineConverter.IsList(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("List<Address>", "Address")]
  [InlineData("Address", "")]
  [InlineData("List<string>", "string")]
  [InlineData("List<string?>", "string?")]
  [InlineData("List<int>", "int")]
  [InlineData("List<int?>", "int?")]
  [InlineData("List<long>", "long")]
  [InlineData("List<long?>", "long?")]
  public void GetListType_ReturnsListType(string test, string expected)
  {
    var actual = LineConverter.GetListType(test);

    Assert.Equal(expected, actual);
  }

  [Fact]
  public void Convert_NullableType_ReturnsTabSpacedNullableType()
  {
    var test = "public string? Name { get; set; }";
    var expected = "    name?: string;";

    var actual = LineConverter.Convert(test);

    Assert.Equal(expected, actual);
  }

  [Theory]
  [InlineData("public class PersonDto", "export interface PersonDto {")]
  [InlineData("public string Name { get; set; }", "    name: string;")]
  [InlineData("public string? Name { get; set; }", "    name?: string;")]
  [InlineData("public int Age { get; set; }", "    age: number;")]
  [InlineData("public int? Age { get; set; }", "    age?: number;")]
  [InlineData("public long DriverLicenceNumber { get; set; }", "    driverLicenceNumber: number;")]
  [InlineData("public long? DriverLicenceNumber { get; set; }", "    driverLicenceNumber?: number;")]
  [InlineData("public List<Address> Addresses { get; set; }", "    addresses: Address[];")]
  public void Convert_CSharpLine_ReturnsTsLine(string test, string expected)
  {
    var actual = LineConverter.Convert(test);

    Assert.Equal(expected, actual);
  }
}
