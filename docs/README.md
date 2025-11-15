Resx Sorter
============
[![Paypal][paypal-shield]][paypal-url] [![Buy me a coffee][coffee-shield]][coffee-url] [![Nuget][nuget-shield]][nuget-url] [![License][license-shield]][license-url] [![GitHub][github-shield]][github-url]

A simple git hook-compatible dotnet tool to sort entries in RESX (Resource) files alphabetically by key. It helps maintain consistency in localization files, reduces merge conflicts in version control, and makes it easier to scan for missing translations.

## Features

- **Pre-commit git hook support**: supports automatic sorting via a git hook using dotnet tool.
- **Alphabetical Sorting**: Sorts RESX entries by key (name) in a case-insensitive manner.
- **Preserves Comments and Metadata**: Retains existing comments (`<comment>`) and value types.
- **Command-Line Interface**: Easy to integrate into build scripts or CI/CD pipelines.
- **Supports Multiple Files**: Sort one or more RESX files in a single run.

## Prerequisites

- .NET 9.
- Basic familiarity with command-line tools.
- Optionally: familiarity with git hooks/bash.

## Installation

### From NuGet
1. `dotnet tool install --global ResxSorter --version 1.0.0`

### From Source

1. Clone this repository:
   ```bash
   git clone https://github.com/Wosiu6/dotnet-resX-sorter.git
   cd dotnet-resX-sorter/src
   ```

2. Build and install the tool:
   ```bash
   dotnet build
   dotnet pack
   dotnet tool install --global --add-source ./nupkg ResxSorter
   ```

## Git Hook Setup
1. Copy both git and setup folder to your git repo root
2. Run the setup:
   ```bash
   cd setup
   .\SetupGithook.ps1
   ```

## Usage
If installed properly, the tool should automatically sort all .resx files you are trying to commit. 

Alternatively, you could use it directly from the command line by running `dotnet sortresx path/to/example.resx,path/to/example1.resx...`

You can also check if files are sorted already (useful for linters): `dotnet sortresx --check path/to/example.resx,path/to/example1.resx...`

[How to use dotnet tools](https://learn.microsoft.com/en-us/dotnet/core/tools/global-tools-how-to-use)
## Troubleshooting
1. Resx files are not sorting: `dotnet tool restore --interactive` should sort you out.

## License

This project is licensed under the BSD 3-Clause License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- CySharp:
  - [ZLogger](https://github.com/Cysharp/ZLogger)
  - [ConsoleAppFramework](https://github.com/Cysharp/ConsoleAppFramework)
 
[paypal-shield]: https://img.shields.io/static/v1?label=PayPal&message=Donate&style=flat-square&logo=paypal&color=blue
[paypal-url]: https://www.paypal.com/donate/?hosted_button_id=MTY5DP7G8G6T4

[coffee-shield]: https://img.shields.io/static/v1?label=BuyMeCoffee&message=Donate&style=flat-square&logo=buy-me-a-coffee&color=orange
[coffee-url]: https://www.buymeacoffee.com/wosiu6

[nuget-shield]: https://img.shields.io/nuget/v/ResxSorter?color=green&label=NuGet
[nuget-url]: https://www.nuget.org/packages/ResxSorter

[license-shield]: https://img.shields.io/badge/License-BSD%203--Clause-purple.svg
[license-url]: https://opensource.org/licenses/BSD-3-Clause

[github-shield]: https://img.shields.io/static/v1?label=&message=GitHub&style=flat-square&logo=github&color=grey
[github-url]: https://github.com/Wosiu6/dotnet-resX-sorter
