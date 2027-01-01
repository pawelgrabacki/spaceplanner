# Space Planner

A 2D room planning desktop app for Windows, built with C# and WPF as a university project.

Set the size of your space, drag furniture from the sidebar onto a top-down view, and arrange the layout.

![01](docs/01.png)

## Features

- Furniture library: office chair, desk, table, bed, couch and armchair
- Drag and drop placement, with 90° rotation
- Adjustable space dimensions and zoom
- Save and load the layout as JSON

## Requirements

- Windows
- .NET 8 SDK, or Visual Studio 2022 with the .NET desktop development workload

## Run

Open `spaceplanner.sln` in Visual Studio and press F5.

Layouts are saved to `%AppData%\SpacePlanner2D\layout.json`.
