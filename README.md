# Image Compressor

<p align="center">
  <img src="ImageCompressor/Resources/ImageCompressor.png" alt="Image Compressor icon" width="144">
</p>

<p align="center">
  <strong>Local JPEG image compression for Windows</strong><br>
  Select an image, choose a quality level, preview the result, and save a compressed JPEG — all on your device.
</p>

<p align="center">
  <a href="https://github.com/iwan0129/ImageCompressor/actions/workflows/ci.yml">
    <img src="https://github.com/iwan0129/ImageCompressor/actions/workflows/ci.yml/badge.svg?branch=master" alt="CI">
  </a>
  &nbsp; Windows 10 1809+ &nbsp; .NET 10
</p>

Image Compressor compresses images locally using GDI+. Images are never uploaded or sent by the app; saving is an explicit action.

![product-screenshot]

<p align="center">
  <a href="https://github.com/iwan0129/ImageCompressor/actions/workflows/ci.yml">
    <img src="https://github.com/iwan0129/ImageCompressor/actions/workflows/ci.yml/badge.svg?branch=master" alt="CI">
  </a>
</p>

---

## Contents

- [Quick start](#quick-start)
- [Features](#features)
- [Architecture](#architecture)
- [Solution structure](#solution-structure)
- [Requirements and dependencies](#requirements-and-dependencies)
- [Configuration](#configuration)
- [Build and run](#build-and-run)
- [Tests and continuous integration](#tests-and-continuous-integration)
- [Security notes](#security-notes)
- [Current limitations](#current-limitations)
- [Codebase guide](#codebase-guide)

## Quick start

You need Windows 10 version 1809 or later, the .NET 10 SDK, and the Microsoft Edge WebView2 Runtime.

From the repository root, restore and run the app:

```powershell
dotnet restore "ImageCompressor.slnx"
dotnet run --project "ImageCompressor\ImageCompressor.csproj"
```

The app opens in a 1200 × 980 normal window. Use the title-bar control to maximize it when needed.

## Features

- Select an image in JPEG, PNG, BMP, GIF, or TIFF format, or drag and drop one directly onto the window.
- Compress the image to JPEG with a quality level from 1 to 100, adjustable with a slider or an exact numeric input.
- Preview the compressed result in the app and compare it with the selected source image.
- See the estimated reduction between the original file and the compressed output.
- Save the compressed image as a `.jpg` file with a save dialog.
- Remember the last-used quality level between launches.
- Minimize the window to the system tray; double-click the tray icon or choose **Open Image Compressor** to restore it. Launching the app again brings the existing instance forward instead of opening a duplicate.
- Uses a custom dark title bar, a generated app icon, and a responsive Blazor interface.

## Architecture

The WPF application hosts a Blazor WebView2 component. Image loading and JPEG compression run in C# with GDI+; the browser UI handles selection, quality configuration, preview display, and file dialogs. Dropped images travel from the WebView2 drop handlers through a native message bridge to the Blazor component.

```mermaid
flowchart LR
    User --> Window["WPF MainWindow"]
    Window --> WebView["BlazorWebView / WebView2"]
    WebView --> Home["Blazor Home component"]
    WebView -- "drop message" --> DropService["DroppedImageService"]
    DropService --> Home
    Home --> FilePicker["WebView file API"]
    Home --> Compressor["JpegCompressor"]
    Compressor --> GdiPlus["GDI+ JPEG encoder"]
    Home --> SaveDialog["WebView save dialog"]
```

## Solution structure

| Area | Files | Responsibility |
|---|---|---|
| WPF host | `ImageCompressor/App.xaml`, `MainWindow.xaml`, and their code-behind files | Register WebView services, host the Blazor component, provide the native window and title bar, manage the system tray icon, and bridge WebView2 drop messages. |
| Drag and drop | `ImageCompressor/Services/DroppedImageService.cs`, `wwwroot/app.js`, `wwwroot/app.css` | Show the drop overlay, forward dropped image files from the WebView to the Blazor component. |
| Blazor UI | `ImageCompressor/Components/Home.razor` | Select and preview an image, configure the quality level, compress on request, and save the result. |
| Compression | `ImageCompressor/Compression/JpegCompressor.cs` | Load images with GDI+, encode them as JPEG with the selected quality, and report invalid input. |
| Web assets | `ImageCompressor/wwwroot/` | Provide the WebView host page, styling, quality persistence, and in-app icon. |
| App resources | `ImageCompressor/Resources/` | Supply the Windows executable/window icon and its PNG artwork. |
| Documentation | `docs/codebase.md` | Describe the app architecture and contributor workflow. |
| Tests | `ImageCompressor.Tests/` | Verify JPEG output, quality handling, and invalid input behavior. |
| CI | `.github/workflows/ci.yml`, `.github/workflows/codeql-analysis.yml` | Build and test on Windows; analyze C# with CodeQL. |
| Solution | `ImageCompressor.slnx` | Include the desktop app and test project. |

## Requirements and dependencies

- Windows 10 version 1809 or later.
- .NET 10 SDK and Windows Desktop runtime.
- Microsoft Edge WebView2 Runtime.
- `Microsoft.AspNetCore.Components.WebView.WindowsForms` hosts Blazor in the WPF window.
- `MSTest.Sdk` provides the Windows-targeted unit test runner.

## Configuration

The quality level is the only user-configured setting and is persisted in WebView2 `localStorage`. No images are stored by the app. WebView2 stores its runtime data under `%LOCALAPPDATA%\Image Compressor\WebView2`.

The UI limits the quality level to 1–100. The compressor class independently rejects values outside that range and throws when the selected file cannot be read as an image.

## Build and run

From the repository root:

```powershell
dotnet restore "ImageCompressor.slnx"
dotnet build "ImageCompressor.slnx" --configuration Release --no-restore
dotnet run --project "ImageCompressor\ImageCompressor.csproj"
```

Open `ImageCompressor.slnx` in Visual Studio 2022 or newer to work with the solution.

## Tests and continuous integration

Run the unit tests with:

```powershell
dotnet test "ImageCompressor.slnx" --configuration Release
```

The Windows CI workflow restores, builds, and tests the solution on pushes to `master` and pull requests. CodeQL separately analyzes the C# project.

## Security notes

- All image processing happens locally with GDI+; images are never uploaded.
- Selected images stay in memory until they are replaced or the app closes; nothing is written to disk until the user chooses **Save JPEG**.
- Saving occurs only through the explicit save dialog.
- Dropped images are read from their original file. Only if the WebView2 runtime cannot deliver file objects, a temporary copy is written under `%TEMP%\Image Compressor` to pass the image bytes to the app.

## Current limitations

- Output is always JPEG, regardless of the input format.
- There is no batch compression and no side-by-side pixel comparison beyond the preview.

## Codebase guide

For the UI host, compression flow, project layout, and test guidance, see the [codebase guide](docs/codebase.md).

[product-screenshot]: Images/Screenshot.png