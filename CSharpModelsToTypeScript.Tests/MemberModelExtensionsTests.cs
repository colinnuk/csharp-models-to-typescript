namespace CSharpModelsToTypeScript.Tests;

public class MemberModelExtensionsTests
{
    [Theory]
    [InlineData("string", "string")]
    [InlineData("int", "number")]
    [InlineData("long", "number")]
    [InlineData("decimal", "number")]
    [InlineData("double", "number")]
    [InlineData("float", "number")]
    [InlineData("bool", "boolean")]
    [InlineData("DateTime", "string")]
    [InlineData("DateTimeOffset", "string")]
    [InlineData("DateOnly", "string")]
    [InlineData("TimeOnly", "string")]
    [InlineData("Guid", "string")]
    [InlineData("Address", "Address")]
    public void MapsSimpleTypes(string csharpType, string expected)
    {
        var member = new Member { Identifier = "Value", Type = csharpType };

        Assert.Equal(expected, member.GetTypeScriptType());
    }

    [Theory]
    [InlineData("int?", "number | null")]
    [InlineData("string?", "string | null")]
    [InlineData("Address?", "Address | null")]
    public void MapsNullableTypes(string csharpType, string expected)
    {
        var member = new Member { Identifier = "Value", Type = csharpType };

        Assert.Equal(expected, member.GetTypeScriptType());
    }

    [Theory]
    [InlineData("int[]", "number[]")]
    [InlineData("int?[]", "(number | null)[]")]
    [InlineData("int[]?", "number[] | null")]
    [InlineData("int?[]?", "(number | null)[] | null")]
    [InlineData("Address[]", "Address[]")]
    public void MapsArrayTypes(string csharpType, string expected)
    {
        var member = new Member { Identifier = "Value", Type = csharpType };

        Assert.Equal(expected, member.GetTypeScriptType());
    }

    [Theory]
    [InlineData("FirstName", "firstName")]
    [InlineData("Id", "id")]
    [InlineData("alreadyCamel", "alreadyCamel")]
    [InlineData("X", "x")]
    public void ConvertsIdentifierToLowerCamelCase(string identifier, string expected)
    {
        var member = new Member { Identifier = identifier, Type = "string" };

        Assert.Equal(expected, member.GetLowerCamelCaseName());
    }
}
