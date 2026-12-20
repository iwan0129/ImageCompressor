# Image Compressor codebase guide

This guide describes the app architecture, compression flow, project layout, and contributor workflow. The feature overview and quick-start commands are in the [README](../README.md).

## Application at a glance

Image Compressor is a Windows desktop app targeting .NET 10. A WPF window hosts the Blazor UI through WebView2. The UI handles image selection, drag-and-drop, quality configuration, preview display, and save dialogs; the C# compressor class loads images and encodes them as JPEG with GDI+.

The solution contains the `ImageCompressor` desktop app and `ImageCompressor.Tests`. The app uses `Microsoft.AspNetCore.Components.WebView.WindowsForms` to host its Blazor root component inside a WPF `WindowsFormsHost`.

```mermaid
flowchart LR
    App["App startup"] --> MainWindow["WPF MainWindow"]
    MainWindow --> Blazor["BlazorWebView"]
    Blazor --> Home["Components/Home.razor"]
    Blazor -- "drop message" --> DropService["Services/DroppedImageService"]
    DropService --> Home
    Home --> FilePicker["OpenFileDialog"]
    Home --> SaveDialog["SaveFileDialog"]
    Home --> JpegCompressor["Compression/JpegCompressor"]
    JpegCompressor --> GdiPlus["System.Drawing JPEG codec"]
    Home --> Preferences["imageCompressorPreferences JS"]
```

## Repository layout

### `ImageCompressor`

The WPF desktop host, Blazor UI, compression logic, and app assets live here.

| Area | Files | Responsibility |
|---|---|---|
| WPF host | `App.xaml`, `App.xaml.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs` | Register WebView services, create the main window, host the Blazor root component, handle native window controls, manage the tray icon, and hook WebView2 web messages for dropped files. |
| Blazor UI | `Components/Home.razor`, `Components/_Imports.razor` | Select and preview an image, accept dropped images, bind the quality control, run compression, format file sizes, and request file saves. |
| Drag and drop | `Services/DroppedImageService.cs` | Publish dropped image file paths from the native message bridge to the Blazor component. |
| Compression | `Compression/JpegCompressor.cs` | Load images with GDI+, encode them as JPEG with the configured quality and LZW compression, and report invalid input. |
| Web assets | `Scripts/app.ts` (compiled to `wwwroot/app.js`), `wwwroot/index.html`, `wwwroot/app.css`, `wwwroot/icon.png` | Provide the WebView host page, responsive dark styling, quality persistence, and in-app icon. The drag-and-drop script is authored in TypeScript and compiled by the `BuildTypeScript` MSBuild target (`package.json`, `tsconfig.json`). |
| App resources | `Resources/ImageCompressor.ico`, `Resources/ImageCompressor.png` | Provide the executable/window icon and its artwork. |
| Assembly metadata | `Properties/AssemblyInfo.cs` | Expose internal compression types to the test assembly and configure WPF theme resources. |

### `ImageCompressor.Tests`

The Windows-targeted MSTest project checks JPEG output validity, quality range handling, smaller output at lower quality, and invalid input behavior.

### GitHub workflows

- `.github/workflows/ci.yml` restores, builds, and tests the solution on Windows.
- `.github/workflows/codeql-analysis.yml` runs CodeQL analysis for C#.

## Startup and WebView2 hosting

`App.OnStartup` registers the Windows Forms Blazor WebView services, creates the service provider, and opens `MainWindow`. The window creates `BlazorWebView`, points it at `wwwroot/index.html`, assigns the shared services, and attaches `Home` as the root component. WebView2 data is stored in the user's local application data directory. Closing the window disposes the WebView.

The WPF window owns the custom title bar and starts in a 1200 × 980 normal window. Resizing and maximize/restore behavior are handled by WPF `WindowChrome`. Minimizing hides the window while keeping the tray icon available; double-clicking the icon or choosing **Open Image Compressor** restores the last non-minimized window state. The app uses a named mutex and activation event to keep one instance per session; a later launch signals the existing instance to restore and activate its window. The tray menu's **Exit** item closes the window and disposes the tray resources.

The quality level is read and written in WebView2 `localStorage`, so the last-used value is restored on later launches.

## Drag and drop

`Scripts/app.ts` (compiled to `wwwroot/app.js`) listens for file drags on the document, shows a drop overlay via `body.drop-active`, and on drop sends the first image file to the host. The primary path uses `chrome.webview.postMessageWithAdditionalObjects` with the `File` object; `MainWindow.xaml.cs` subscribes to `CoreWebView2.WebMessageReceived`, extracts the `CoreWebView2File` path, and publishes it through `DroppedImageService`. If the runtime cannot deliver file objects, the script falls back to posting base64 bytes, which the host writes to `%TEMP%\Image Compressor` before publishing. `Home` loads the published path the same way as a dialog-selected image.

## Compression flow

1. `Home` opens a file dialog restricted to image formats (JPEG, PNG, BMP, GIF, TIFF) and reads the selected file into memory, or receives a dropped image path from `DroppedImageService`.
2. The component builds a downscaled preview so large images display quickly without blocking the UI thread on the full-size decode.
3. The quality level is set with either a slider or a numeric input; both are bound to the same value and clamped to 1–100.
4. **Compress JPEG** creates a `JpegCompressor` with the configured quality and passes the image stream. The compressor validates the quality range, finds the JPEG codec, and encodes the image with `Encoder.Quality` and LZW compression.
5. If the stream cannot be read as an image, the compressor raises an `InvalidOperationException` that the UI shows as a status message.
6. `Home` displays the compressed preview, the output size, and the estimated reduction versus the source file.
7. **Save JPEG** runs only when the user chooses it, through the native save dialog with a `.jpg` filter.

Both file dialogs are opened from `async` handlers that call `Task.Yield` first. Opening a native modal dialog synchronously inside a Blazor event handler makes WebView2 run a message loop reentrantly, which the host aborts with a reentrance breakpoint (`0x80000003` in `EmbeddedBrowserWebView.dll`) after roughly 20–30 seconds.

The UI bounds are usability limits; the compressor class also validates the quality range so callers outside the UI cannot request invalid encodings.

## Build and tests

Use the solution file for restore, build, and tests:

```powershell
dotnet restore "ImageCompressor.slnx"
dotnet build "ImageCompressor.slnx" --configuration Release --no-restore
dotnet test "ImageCompressor.slnx" --configuration Release --no-restore
```

The .NET build also compiles the web script: the `BuildTypeScript` target runs `tsc` (`Scripts/app.ts` → `wwwroot/app.js`) before the app build, installing npm dependencies via `Install-TypeScript.ps1` when `node_modules` is missing. Standalone commands: `npm run build` and `npm run typecheck` in `ImageCompressor`.

Tests live beside the app in `ImageCompressor.Tests`. The app grants that test assembly internal access so compression implementation details remain non-public.

The CI workflow runs these project checks on `windows-latest`; CodeQL runs as a separate workflow.