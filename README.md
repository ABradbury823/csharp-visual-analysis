# csharp-visual-analysis

[![CI/CD](https://github.com/ABradbury823/csharp-visual-analysis/actions/workflows/ci-cd.yml/badge.svg?event=push)](https://github.com/ABradbury823/csharp-visual-analysis/actions/workflows/ci-cd.yml)

Visual Studio extension for analyzing C# projects and creating a UML class diagram visualization in the editor.

## Usage

1. Open a C# project in Visual Studio. An example project can be found in the [visualizer-sample-project repository](https://github.com/ABradbury823/visualizer-sample-project).
2. Open the visualizer tool window by going to **View > Other Windows > C# Project Visualizer**. The window will initially be docked next to the Solution Explorer. It is recommended to un-dock the visualizer window and enlarge it to have more space for the class diagram.
3. Select the project to analyze from the _Select Project_ ComboBox. The ComboBox will list all projects in the opened solution.
4. Click the `Generate Class Diagram` button to analyze the project and display the UML class diagram.

## Installation

Prerequisites: Visual Studio 2022 or later

The extension is available as a Visual Studio extension package (.vsix). To install the extension, download the latest release from the [Releases](https://github.com/ABradbury823/csharp-visual-analysis/releases) page.

Once the .vsix file is downloaded, double-click it and follow the prompts to install the extension into Visual Studio. After installation, you may need to restart Visual Studio for the extension to be available.

The extension can be uninstalled at any time by using Visual Studio's extension management window under **Extensions > Manage Extensions**.

## Running Locally

Prerequisites: Windows is required to build the source code.

Follow these steps to run the extension locally for development and testing:

1. Install Visual Studio 2022. Include the following workloads in the _Visual Studio Installer_:
   - _.NET desktop development_ (for building .NET projects)
     - Include the optional component _.NET Framework 4.8 development tools_ (for building projects targeting .NET Framework)
   - _Visual Studio extension development_ (VS SDK, for building and testing the Visual Studio extension)
2. Clone this repository and open the solution in Visual Studio.
3. In Visual Studio, install the _Extensibility Essentials 2022_ by going to **Extensions > Manage Extensions**, searching for _extensibility_, and installing it.
4. Run the extension in the Experimental Instance by pressing F5 or selecting **Debug > Start Debugging**. This will launch a new instance of Visual Studio with the extension installed.
5. Follow the steps in the [_Usage_](#usage) section above to test the extension in the Experimental Instance.

## Known Issues

- Certain object types are not supported by the analysis and are currently ignored in the analysis result.
  - This is most noticeable with `records` that do not have an explicit `class` or `struct` modifier, which is a common syntax for defining data model objects in C# projects.
- There are cases where duplicate type names (i.e. specific generated files typically found in `\bin` or `\obj` directories) can appear in the analysis result, which will throw an error when generating the class diagram. The extension filters out files in `\bin` and `\obj` directories, but these duplicate cases may occur if the build output directories are changed.
