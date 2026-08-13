# Project rules for Claude

## What this is

LinearCongruenceGenerator is a small class library with one algorithm in it: a linear congruential
generator, `y = ((a * y) + b) % m`. It is a port of the Java repository
[LinearCongruenceGenerator](https://github.com/SeppPenner/LinearCongruenceGenerator), locally at
`D:\Projekte\Github\Java\LinearCongruenceGenerator`, and the two Readme files link each other. The
repository is **not** published as a NuGet package: no `GeneratePackageOnBuild`, no push script, no
installer. Consumers copy the class or reference the project.

One solution `src/LinearCongruenceGenerator.sln` with exactly two projects:

- `src/LinearCongruenceGenerator/LCG.csproj`, `OutputType` `Library`, the actual code.
- `src/LinearCongruenceGenerator.Tests/LCG.Tests.csproj`, MSTest, added in version 1.0.10.0.

Layout inside `src/LinearCongruenceGenerator`:

- `LinearCongruenceGenerator.cs`: the whole library. The constructor validates and stores the
  parameters through the private `Init`, `CheckForInitError` and `SetInit`, the public `NextLong`,
  `NextInt` and `NextDouble` advance the state and return it. `NextInt` and `NextDouble` delegate to
  `NextLong`, so the formula exists exactly once, keep it that way.
- `ExampleUsage.cs`: the sample from the Readme as compilable code, see the quirks below.
- `GlobalUsings.cs`: holds nothing but the `#pragma warning disable IDE0065` pair, because
  `ImplicitUsings` already brings in `System`.
- `License.txt`: a copy of the root `License.txt`, byte for byte identical.

Layout inside `src/LinearCongruenceGenerator.Tests`:

- `LinearCongruenceGeneratorTests.cs`: the expected sequence for the parameters of `ExampleUsage`,
  the repeatability of two generators with the same parameters, the range of `NextLong` and
  `NextDouble`, the truncation of `NextInt`, and every branch of the parameter check including the
  boundary `a == m` and `b == m`. The expected values are literals, computed independently of the
  library, that is what makes them a regression test.
- `GlobalUsings.cs`: the MSTest using. There is deliberately no `global using LCG;`, the test
  namespace `LCG.Tests` already sees the library namespace.

Repository root: `README.md` (the only user documentation, with the usage sample), `Changelog.md`,
`License.txt` (MIT), `.gitattributes` and `.gitignore`. The editorconfig sits one level below in
`src/.editorconfig`. There is no `Updating.md`, no `HowToUse.md` and no screenshots.

## Build

```powershell
dotnet build src/LinearCongruenceGenerator.sln
```

```powershell
dotnet test src/LinearCongruenceGenerator.sln
```

- Single target framework `net10.0` in both projects, no multi-targeting, no `RuntimeIdentifiers`.
  Nothing in the code is Windows specific.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled in both projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.10-1` for the first
  commit after tag `1.0.10`. There is no `GitVersion.yml`, the defaults apply. Never edit a version
  property or an assembly version by hand.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/LinearCongruenceGenerator.sln --source https://api.nuget.org/v3/index.json`.
  `dotnet test` does **not** accept `--source`, so in that situation build first and then run
  `dotnet test src/LinearCongruenceGenerator.sln --no-build`.
- Tests are MSTest, in the single test project `src/LinearCongruenceGenerator.Tests`, which follows
  the same package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 12
  tests, they need no network, no fixture and no file on disk, and they leave the working tree
  untouched. Never claim a test run happened without running it.
- There is nothing to run beyond the tests. The library has no entry point, and `ExampleUsage` does
  not execute anything.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions. A member
  that throws documents it with `<exception cref="..."/>`.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into the `GlobalUsings.cs` of the respective project, inside the
  existing `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig
  requires usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`),
  which global usings cannot satisfy, that is what the pragma is for. Do not add other pragmas. The
  comment text in that block is German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- The source files are UTF-8 **without** BOM, with CRLF, and the `ä` of `Hämmer` is stored as
  `C3 A4`. Keep that when editing the header blocks.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **Three spellings of the same name.** The GitHub repository is `LinearCongruenceGeneratorC-`
  (with the trailing hyphen), the solution and the project folder are `LinearCongruenceGenerator`,
  the project file, the assembly and the namespace are `LCG`. The test project follows that scheme:
  folder `LinearCongruenceGenerator.Tests`, project file `LCG.Tests.csproj`, namespace `LCG.Tests`.
- **`CheckForInitError` returns a `bool` that is always `false`.** Either it throws or it returns
  `false`, so the `if (!CheckForInitError(...))` in `Init` never skips `SetInit`. That is a leftover
  of the Java original, which had a checked `WrongParameterException`. Keep the shape, new checks go
  into `CheckForInitError` as another `throw`.
- **The port and the Java original are kept in sync by hand.** Up to 1.0.9.0 the C# code was a
  literal translation of `LinearCongruenceGenerator.java`, typos in the message texts included. Two
  bugs were fixed on both sides at the same time, here in 1.0.10.0 and in the Java repository in its
  1.0.2.0: the parameter check threw the wrong exception type, and `NextDouble` returned the raw
  state, which made it a duplicate of `NextLong`. The exception types stay different on purpose,
  `ArgumentOutOfRangeException` here and `IllegalArgumentException` there. Before 1.0.10.0 this
  method threw a `TypeLoadException`, the port's stand-in for the Java `WrongParameterException`
  whose class was never committed in the Java repository at all, so that code did not even compile.
  The Java class also has getters and setters for m, a, b and y, the C# class deliberately does not.
  A change to the algorithm belongs into both repositories.
- **`NextInt` truncates.** The cast from `long` to `int` is unchecked, so with the sample parameter
  `m = 2^32` roughly half of the values come back negative. That is intended and covered by a test,
  it is not a sign error.
- **The y value is not validated.** Only m, a and b are checked. A y value larger than or equal to m
  is legal, the first `%` pulls it back into the range.
- **`ExampleUsage` ships inside the library.** It is a `public` class whose only member is an
  assigned but never read private field, and it exists so that the Readme sample is known to
  compile. It is not a demo project, there is nothing to start, and it prints nothing.
- **`License.txt` exists twice**, in the root and inside `src/LinearCongruenceGenerator`, with
  identical content. Both are tracked.
- **The Changelog has no entries for 1.0.2 and 1.0.3**, although both tags exist. Do not invent
  them, and do not renumber anything to close the gap.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no `.github` folder and no pipeline file here.
  The Readme is spelled `README.md` here, several sibling repositories use `Readme.md`.
- **`src/LinearCongruenceGenerator.sln.DotSettings`** is tracked and holds nothing but a ReSharper
  user dictionary with the single entry `H_00E4mmer`. Leave it alone.
- **`.gitattributes` sets `* text=auto`**, every rule of the Visual Studio template below it is
  commented out. `core.autocrlf` is `true` on the development machine, which is what keeps the
  working tree on CRLF. A binary file added later needs its own rule.
- **The solution file is kept minimal by hand.** It lists `Debug|Any CPU` and `Release|Any CPU` and
  nothing else. `dotnet sln add` would additionally invent `x64` and `x86` configurations and two
  solution folders, so add a project by editing the two blocks of the `.sln` instead, exactly as the
  existing entry does it.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.10.0 (2026-08-13)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.9`, `1.0.8`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.10.0`), the tag has three (`1.0.10`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.10-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
