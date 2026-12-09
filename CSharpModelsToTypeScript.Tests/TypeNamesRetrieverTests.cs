namespace CSharpModelsToTypeScript.Tests;

public class TypeNamesRetrieverTests
{
    [Fact]
    public void ReturnsOnlyComplexTypes()
    {
        List<Member> members =
        [
            new() { Identifier = "Id", Type = "Guid" },
            new() { Identifier = "Name", Type = "string" },
            new() { Identifier = "Count", Type = "int?" },
            new() { Identifier = "Home", Type = "Address" },
            new() { Identifier = "Status", Type = "OrderStatus?" },
        ];

        var result = TypeNamesRetriever.GetImportedTypeNames(members);

        Assert.Equal(["Address", "OrderStatus"], result);
    }

    [Fact]
    public void StripsArrayAndNullableMarkersAndDeduplicates()
    {
        List<Member> members =
        [
            new() { Identifier = "Billing", Type = "Address" },
            new() { Identifier = "Previous", Type = "Address[]" },
            new() { Identifier = "Maybe", Type = "Address?[]?" },
        ];

        var result = TypeNamesRetriever.GetImportedTypeNames(members);

        Assert.Equal(["Address"], result);
    }

    [Fact]
    public void ReturnsEmptyListWhenAllTypesArePrimitive()
    {
        List<Member> members =
        [
            new() { Identifier = "Id", Type = "int" },
            new() { Identifier = "Enabled", Type = "bool" },
        ];

        Assert.Empty(TypeNamesRetriever.GetImportedTypeNames(members));
    }
}
