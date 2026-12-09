# C# models to TypeScript

[![NuGet](https://img.shields.io/nuget/v/CSharpModelsToTypeScript.svg)](https://www.nuget.org/packages/CSharpModelsToTypeScript)
[![CI](https://github.com/colinnuk/csharp-models-to-typescript/actions/workflows/ci.yml/badge.svg)](https://github.com/colinnuk/csharp-models-to-typescript/actions/workflows/ci.yml)

A .NET tool that creates TypeScript files from your C# domain models, records, enums and types. Other tools do this too; what makes this one different is that it uses [Roslyn (the .NET compiler platform)](https://github.com/dotnet/roslyn) to parse the source files, so there's no hand-written parser to maintain.

## Install

The tool is published on [NuGet](https://www.nuget.org/packages/CSharpModelsToTypeScript) and needs the .NET 10 runtime or later.

Install it globally:

```
dotnet tool install -g CSharpModelsToTypeScript
```

Or install it as a local tool for your repository (recommended when running it as part of a build):

```
dotnet new tool-manifest   # only if you don't already have .config/dotnet-tools.json
dotnet tool install CSharpModelsToTypeScript
```

To update to the latest version, use `dotnet tool update` with the same arguments.

## How to use

Create an options JSON file (for example `csharptotypescript.json`) in the folder where you'll run the tool:

```json
{
  "InputFolder": "C:\\path-to-csharp-models",
  "OutputFolder": "C:\\path-to-typescript-output",
  "LineEnding": "\n",
  "IndentSize": 2,
  "UseSemiColon": false,
  "UseSingleQuote": true
}
```

| Option           | Required | Default | Description                                                      |
| ---------------- | -------- | ------- | ---------------------------------------------------------------- |
| `InputFolder`    | Yes      |         | Folder searched recursively for `*.cs` files.                    |
| `OutputFolder`   | Yes      |         | Folder the `.ts` files are written to. One file per type.        |
| `LineEnding`     | No       | `"\n"`  | Line ending used in generated files.                             |
| `IndentSize`     | No       | `2`     | Number of spaces used for indentation.                           |
| `UseSemiColon`   | No       | `false` | End statements with `;`.                                         |
| `UseSingleQuote` | No       | `true`  | Use `'` rather than `"` for import paths and enum string values. |

Then run the tool, passing the options file:

```
csharptotypescript csharptotypescript.json
```

If you installed it as a local tool, run it with `dotnet csharptotypescript csharptotypescript.json`.

### Example

Given this C#:

```csharp
public class Person
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int? Age { get; set; }
    public Address[] Addresses { get; set; }
    public Status Status { get; set; }

    [JsonIgnore]
    public string Secret { get; set; }
}

public enum Status
{
    Active,
    Archived
}
```

The tool writes `Person.ts`:

```ts
import { Address } from './Address'
import { Status } from './Status'

export interface Person {
  id: string
  name: string
  age: number | null
  addresses: Address[]
  status: Status
}
```

and `Status.ts`:

```ts
export enum Status {
  Active = 'Active',
  Archived = 'Archived'
}
```

### What gets converted

- Classes, interfaces and records (including record primary constructor parameters), with generic type parameters kept.
- Public properties and fields. Private, `static` and `const` members, and anything marked `[JsonIgnore]`, are skipped.
- Member names are converted to lower camel case.
- `string`, `Guid`, `DateTime`, `DateTimeOffset`, `DateOnly` and `TimeOnly` become `string`; numeric types become `number`; `bool` becomes `boolean`.
- Nullable types (`int?`) become `number | null`, and arrays become `T[]`.
- Any other type is assumed to be another generated model and is imported from `./TypeName`.
- Enums become string enums. A member with an explicit value (`Archived = 5`) uses that value.

## Run it on every build

To regenerate the TypeScript whenever your project builds, install the tool locally (see above) and add this target to your `.csproj`:

```xml
<Target Name="csharptotypescript" AfterTargets="AfterBuild">
  <Exec Command="dotnet tool restore" />
  <Exec Command="dotnet csharptotypescript $(ProjectDir)csharptotypescript.json" />
</Target>
```

## Building from source

```
dotnet build
dotnet test
```

Building the tool project also produces the NuGet package in `CSharpModelsToTypeScript/package`.

## License

MIT. Adapted from [csharp-models-to-typescript](https://github.com/svenheden/csharp-models-to-typescript) by [Jonathan Svenheden](https://github.com/svenheden).
