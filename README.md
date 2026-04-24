# csharp-visual-analysis

[![CI/CD](https://github.com/ABradbury823/csharp-visual-analysis/actions/workflows/ci-cd.yml/badge.svg?event=push)](https://github.com/ABradbury823/csharp-visual-analysis/actions/workflows/ci-cd.yml)

Visual Studio extension for analyzing C# projects and creating a UML class diagram visualization in the editor.

## Installation

The extension is available as a Visual Studio extension package (.vsix)

## Running Locally

1. Install Visual Studio 2022. Include the following workloads in the *Visual Studio Installer*:
   - *.NET desktop development* (for building .NET projects)
     - Include the optional component *.NET Framework 4.8 development tools* (for building projects targeting .NET Framework)
   - *Visual Studio extension development* (VS SDK, for building and testing the Visual Studio extension)
2. Clone this repository and open the solution in Visual Studio.
3. In Visual Studio, install the *Extensibility Essentials 2022* by going to **Extensions > Manage Extensions**, searching for *extensibility*, and installing it.
4. Run the extension in the Experimental Instance by pressing F5 or selecting **Debug > Start Debugging**. This will launch a new instance of Visual Studio with the extension installed.
5. Open a C# project in the Experimental Instance. An example project can be found in the [visualizer-sample-project repository](https://github.com/ABradbury823/visualizer-sample-project).
6. Open the visualizer tool window by going to **View > Other Windows > C# Project Visualizer**. The window will initially be docked next to the Solution Explorer. It is recommended to un-dock the visualizer window and enlarge it to have more space for the class diagram.
7. Click the `Generate Class Diagram` button to analyze the project and display the UML class diagram.
