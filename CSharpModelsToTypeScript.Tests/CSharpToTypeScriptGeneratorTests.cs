namespace CSharpModelsToTypeScript.Tests;

public sealed class CSharpToTypeScriptGeneratorTests : IDisposable
{
    private readonly string _outputFolder =
        Directory.CreateTempSubdirectory("csharp-models-to-typescript-tests-").FullName;

    public void Dispose() => Directory.Delete(_outputFolder, recursive: true);

    private CSharpToTypeScriptGenerator CreateGenerator(
        bool useSemiColon = false, bool useSingleQuote = true, int indentSize = 2) =>
        new(new Options
        {
            InputFolder = _outputFolder,
            OutputFolder = _outputFolder,
            UseSemiColon = useSemiColon,
            UseSingleQuote = useSingleQuote,
            IndentSize = indentSize,
        });

    private string ReadOutput(string name) => File.ReadAllText(Path.Combine(_outputFolder, $"{name}.ts"));

    private static Model PersonModel() => new()
    {
        ModelName = "Person",
        Members =
        [
            new Member { Identifier = "Name", Type = "string" },
            new Member { Identifier = "Age", Type = "int?" },
            new Member { Identifier = "Home", Type = "Address" },
        ],
        ImportedTypeNames = ["Address"],
    };

    [Fact]
    public void WritesInterfaceWithImports()
    {
        CreateGenerator().GenerateTypeScriptForModel(PersonModel());

        Assert.Equal(
            "import { Address } from './Address'\n" +
            "\n" +
            "export interface Person {\n" +
            "  name: string\n" +
            "  age: number | null\n" +
            "  home: Address\n" +
            "}\n",
            ReadOutput("Person"));
    }

    [Fact]
    public void HonoursSemiColonAndIndentOptions()
    {
        CreateGenerator(useSemiColon: true, indentSize: 4).GenerateTypeScriptForModel(PersonModel());

        Assert.Equal(
            "import { Address } from './Address';\n" +
            "\n" +
            "export interface Person {\n" +
            "    name: string;\n" +
            "    age: number | null;\n" +
            "    home: Address;\n" +
            "}\n",
            ReadOutput("Person"));
    }

    [Fact]
    public void OmitsImportBlockWhenNoComplexTypes()
    {
        var model = new Model
        {
            ModelName = "Point",
            Members = [new Member { Identifier = "X", Type = "double" }],
            ImportedTypeNames = [],
        };

        CreateGenerator().GenerateTypeScriptForModel(model);

        Assert.Equal("export interface Point {\n  x: number\n}\n", ReadOutput("Point"));
    }

    [Theory]
    [InlineData(true, "'")]
    [InlineData(false, "\"")]
    public void WritesStringEnum(bool useSingleQuote, string quote)
    {
        var enumModel = new EnumModel
        {
            Identifier = "Status",
            Values = new() { ["Active"] = "Active", ["Archived"] = "Archived" },
        };

        CreateGenerator(useSingleQuote: useSingleQuote).GenerateTypeScriptForEnum(enumModel);

        Assert.Equal(
            "export enum Status {\n" +
            $"  Active = {quote}Active{quote},\n" +
            $"  Archived = {quote}Archived{quote}\n" +
            "}\n",
            ReadOutput("Status"));
    }
}
