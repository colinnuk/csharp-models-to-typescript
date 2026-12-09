using Microsoft.CodeAnalysis.CSharp;

namespace CSharpModelsToTypeScript.Tests;

public class CollectorTests
{
    private static List<Model> CollectModels(string source)
    {
        var collector = new ModelCollector();
        collector.Visit(CSharpSyntaxTree.ParseText(source).GetRoot());
        return collector.Models;
    }

    private static List<EnumModel> CollectEnums(string source)
    {
        var collector = new EnumCollector();
        collector.Visit(CSharpSyntaxTree.ParseText(source).GetRoot());
        return collector.Enums;
    }

    [Fact]
    public void CollectsClassPropertiesAndPublicFields()
    {
        var models = CollectModels("""
            public class Person
            {
                public string Name { get; set; }
                public int Age;
                public Address Home { get; set; }
            }
            """);

        var model = Assert.Single(models);
        Assert.Equal("Person", model.ModelName);
        Assert.Equal(
            [("Age", "int"), ("Name", "string"), ("Home", "Address")],
            model.Members.Select(m => (m.Identifier, m.Type)));
        Assert.Equal(["Address"], model.ImportedTypeNames);
    }

    [Fact]
    public void SkipsPrivateStaticConstAndJsonIgnoredMembers()
    {
        var models = CollectModels("""
            public class Settings
            {
                public string Visible { get; set; }
                private string Hidden { get; set; }
                public static string Shared { get; set; }
                public const int Max = 10;
                [JsonIgnore]
                public string Ignored { get; set; }
            }
            """);

        var member = Assert.Single(Assert.Single(models).Members);
        Assert.Equal("Visible", member.Identifier);
    }

    [Fact]
    public void CollectsRecordPrimaryConstructorParametersAndProperties()
    {
        var models = CollectModels("""
            public record Order(Guid Id, decimal Total)
            {
                public string? Note { get; init; }
            }
            """);

        var model = Assert.Single(models);
        Assert.Equal("Order", model.ModelName);
        Assert.Equal(["Id", "Total", "Note"], model.Members.Select(m => m.Identifier));
    }

    [Fact]
    public void CollectsInterfacesAndGenericTypeParameters()
    {
        var models = CollectModels("""
            public interface IPage<T>
            {
                T[] Items { get; set; }
                int Total { get; set; }
            }
            """);

        var model = Assert.Single(models);
        Assert.Equal("IPage<T>", model.ModelName);
        Assert.Equal(["Items", "Total"], model.Members.Select(m => m.Identifier));
    }

    [Fact]
    public void CollectsBaseClasses()
    {
        var models = CollectModels("public class Dog : Animal, IPet { }");

        Assert.Equal(["Animal", "IPet"], Assert.Single(models).BaseClasses);
    }

    [Fact]
    public void CollectsEnumValuesUsingNamesOrExplicitValues()
    {
        var enums = CollectEnums("""
            public enum Status
            {
                Active,
                Archived = 5,
            }
            """);

        var model = Assert.Single(enums);
        Assert.Equal("Status", model.Identifier);
        Assert.Equal("Active", model.Values["Active"]);
        Assert.Equal("5", model.Values["Archived"]);
    }
}
