using CSharpToTS;

namespace CSharpToTSTests;

public class ToTypeScriptConverterTests
{
    [Fact]
    public void ToTrimmedList_ReceiveMultiLineString_ReturnsListOfTrimmedLines()
    {
        // Arrange
        var test = @"public class PersonDto 
        { 
            public string Name { get; set; }
            public int Age { get; set; }
            public string Gender { get; set; }
            public long? DriverLicenceNumber { get; set; }
        }";
        var expectedLength = 7;
        var expectedFirsLine = "public class PersonDto";
        var expectedLastLine = "}";

        // Act
        var actual = ToTypeScriptConverter.ToTrimmedList(test);

        // Assert
        Assert.Equal(expectedLength, actual.Count);
        Assert.Equal(expectedFirsLine, actual[0]);
        Assert.Equal(expectedLastLine, actual[actual.Count - 1]);
    }

    [Fact]
    public void ToTrimmedList_ReceiveMultiLineStringWithNestedClass_ReturnsListOfOneLines()
    {
        // Arrange
        var test = @"public class PersonDto 
        { 
            public string Name { get; set; }
            public int Age { get; set; }
            public string Gender { get; set; }
            public long? DriverLicenceNumber { get; set; }
            public List<Address> Addresses { get; set; }
            public class Address
            {
                public int StreetNumber { get; set; }
                public string StreetName { get; set; }
                public string Suburb { get; set; }
                public int PostCode { get; set; }
            }
        }";
        var expectedLength = 15;
        var expectedFirsLine = "public class PersonDto";
        var expectedLine7 = "public List<Address> Addresses { get; set; }";
        var expectedLine8 = "public class Address";
        var expectedLastLine = "}";

        // Act
        var actual = ToTypeScriptConverter.ToTrimmedList(test);

        // Assert
        Assert.Equal(expectedLength, actual.Count);
        Assert.Equal(expectedFirsLine, actual[0]);
        Assert.Equal(expectedLine7, actual[6]);
        Assert.Equal(expectedLine8, actual[7]);
        Assert.Equal(expectedLastLine, actual[actual.Count - 1]);
    }

    [Fact]
    public void Convert_ReceiveMultiLineString_ReturnsTSMultiLineString()
    {
        // Arrange
        var test = @"public class PersonDto 
        { 
            public string Name { get; set; }
            public int Age { get; set; }
            public string Gender { get; set; }
            public long? DriverLicenceNumber { get; set; }
        }";
        var expected =
@"export interface PersonDto {
    name: string;
    age: number;
    gender: string;
    driverLicenceNumber?: number;
}";

        // Act
        var actual = ToTypeScriptConverter.Convert(test);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Convert_ReceiveMultiLineStringWithNestedClass_ReturnsTSMultiLineStringForMultipleInterfaces()
    {
        // Arrange
        var test = @"public class PersonDto 
        { 
            public string Name { get; set; }
            public int Age { get; set; }
            public string Gender { get; set; }
            public long? DriverLicenceNumber { get; set; }
            public List<Address> Addresses { get; set; }
            public class Address
            {
                public int StreetNumber { get; set; }
                public string StreetName { get; set; }
                public string Suburb { get; set; }
                public int PostCode { get; set; }
            }
        }";
        var expected =
@"export interface PersonDto {
    name: string;
    age: number;
    gender: string;
    driverLicenceNumber?: number;
    addresses: Address[];
}
export interface Address {
    streetNumber: number;
    streetName: string;
    suburb: string;
    postCode: number;
}";

        // Act
        var actual = ToTypeScriptConverter.Convert(test);

        // Assert
        Assert.Equal(expected, actual);
    }
}
