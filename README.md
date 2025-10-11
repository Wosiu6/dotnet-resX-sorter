# .NET ResX Sorter

[![License: BSD 3-Clause](https://img.shields.io/badge/License-BSD%203--Clause-blue.svg)](https://opensource.org/licenses/BSD-3-Clause)
[![NuGet](https://img.shields.io/nuget/v/dotnet-resx-sorter?color=blue&label=NuGet)](https://www.nuget.org/packages/dotnet-resx-sorter) <!-- Placeholder; update if published -->

A simple .NET command-line tool to sort entries in RESX (Resource) files alphabetically by key. This helps maintain consistency in localization files, reduces merge conflicts in version control, and makes it easier to scan for missing translations.

## Features

- **Pre-commit git hook support**: supports automatic sorting via a git hook using dotnet tool.
- **Alphabetical Sorting**: Sorts RESX entries by key (name) in a case-insensitive manner.
- **Preserves Comments and Metadata**: Retains existing comments (`<comment>`) and value types.
- **Command-Line Interface**: Easy to integrate into build scripts or CI/CD pipelines.
- **Supports Multiple Files**: Sort one or more RESX files in a single run.

## Prerequisites

- .NET 8.
- Basic familiarity with command-line tools.
- Optionally: familiarity with git hooks/bash.

## Installation

### Via NuGet (Recommended)

Install the global tool:

```bash
dotnet tool install --global dotnet-resx-sorter
```

Update to the latest version:

```bash
dotnet tool update --global dotnet-resx-sorter
```

### From Source

1. Clone this repository:
   ```bash
   git clone https://github.com/Wosiu6/dotnet-resX-sorter.git
   cd dotnet-resX-sorter
   ```

2. Build and install the tool:
   ```bash
   dotnet build
   dotnet tool install --global --add-source ./nupkg dotnet-resx-sorter
   ```

## Usage

Run the tool from the command line. The basic syntax is:

```bash
dotnet resxsorter [options] <file1.resx> [file2.resx ...]
```

## License

This project is licensed under the BSD 3-Clause License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- CySharp:
  - [ZLogger](https://github.com/Cysharp/ZLogger)
  - [ConsoleAppFramework](https://github.com/Cysharp/ConsoleAppFramework)

*Built with ❤️ for cleaner RESX files.*
