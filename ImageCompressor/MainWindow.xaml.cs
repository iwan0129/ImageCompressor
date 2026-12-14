using ImageCompressor.Components;
using ImageCompressor.Services;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Web.WebView2.Core;
using System.Drawing;
using System.Runtime.InteropServices;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Resources;
using System.Windows.Forms;

namespace ImageCompressor;

public partial class MainWindow : Window
{
    private readonly BlazorWebView blazorWebView;
    private readonly ContextMenuStrip trayContextMenu;
    private readonly Icon trayAppIcon;
    private readonly Stream trayIconStream;
    private readonly NotifyIcon trayIcon;
    private WindowState lastNonMinimizedState = WindowState.Normal;

    public MainWindow()
    {
        InitializeComponent();

        StreamResourceInfo iconResource = System.Windows.Application.GetResourceStream(
            new Uri("pack://application:,,,/Resources/ImageCompressor.ico"))
            ?? throw new InvalidOperationException("The application tray icon resource could not be loaded.");
        trayIconStream = iconResource.Stream;
        trayAppIcon = new Icon(trayIconStream);
        trayContextMenu = new ContextMenuStrip();
        trayContextMenu.Items.Add("Open Image Compressor", null, (_, _) => RestoreFromTray());
        trayContextMenu.Items.Add(new ToolStripSeparator());
        trayContextMenu.Items.Add("Exit", null, (_, _) => Close());
        trayIcon = new NotifyIcon
        {
            ContextMenuStrip = trayContextMenu,
            Icon = trayAppIcon,
            Text = "Image Compressor",
            Visible = true
        };
        trayIcon.DoubleClick += (_, _) => RestoreFromTray();

        blazorWebView = new AppBlazorWebView
        {
            HostPage = "wwwroot\\index.html",
            Services = ((App)System.Windows.Application.Current).Services
        };
        blazorWebView.BlazorWebViewInitializing += (_, args) =>
        {
            args.UserDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Image Compressor",
                "WebView2");
        };
        blazorWebView.RootComponents.Add(new RootComponent("#app", typeof(Home), null));
        webViewHost.Child = blazorWebView;

        _ = HookDroppedImageMessagesAsync(((App)System.Windows.Application.Current).Services.GetRequiredService<DroppedImageService>());
    }

    private async Task HookDroppedImageMessagesAsync(DroppedImageService droppedImageService)
    {
        CoreWebView2? coreWebView = null;

        for (int attempt = 0; coreWebView is null && attempt < 300; attempt++)
        {
            coreWebView = blazorWebView.WebView?.CoreWebView2;
            if (coreWebView is null)
            {
                await Task.Delay(100);
            }
        }

        if (coreWebView is null)
        {
            return;
        }

        // Explicitly allow external file drops so they reach the web content drop handlers.
        if (blazorWebView.WebView is not null && !blazorWebView.WebView.IsDisposed)
        {
            blazorWebView.WebView.AllowExternalDrop = true;
        }

        coreWebView.WebMessageReceived += (_, args) => HandleDroppedImageMessage(args, droppedImageService);
    }

    private static void HandleDroppedImageMessage(CoreWebView2WebMessageReceivedEventArgs args, DroppedImageService droppedImageService)
    {
        try
        {
            if (string.Equals(args.TryGetWebMessageAsString(), "imageDropped", StringComparison.Ordinal))
            {
                foreach (object additionalObject in args.AdditionalObjects)
                {
                    if (additionalObject is CoreWebView2File file && !string.IsNullOrEmpty(file.Path))
                    {
                        droppedImageService.Publish(file.Path);
                        return;
                    }
                }

                return;
            }

            using JsonDocument json = JsonDocument.Parse(args.WebMessageAsJson);
            if (json.RootElement.ValueKind == JsonValueKind.Object
                && json.RootElement.TryGetProperty("type", out JsonElement type)
                && type.ValueKind == JsonValueKind.String
                && string.Equals(type.GetString(), "imageDroppedBytes", StringComparison.Ordinal)
                && json.RootElement.TryGetProperty("data", out JsonElement data)
                && data.ValueKind == JsonValueKind.String)
            {
                string fileName = json.RootElement.TryGetProperty("name", out JsonElement name)
                    ? name.GetString() ?? "dropped-image"
                    : "dropped-image";
                string tempDirectory = Path.Combine(Path.GetTempPath(), "Image Compressor");
                Directory.CreateDirectory(tempDirectory);
                string tempFilePath = Path.Combine(tempDirectory, $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}");
                File.WriteAllBytes(tempFilePath, Convert.FromBase64String(data.GetString() ?? string.Empty));
                droppedImageService.Publish(tempFilePath);
            }
        }
        catch (Exception exception) when (exception is JsonException or FormatException or InvalidOperationException or COMException or ArgumentException)
        {
            // Ignore malformed or unrelated web messages; drop delivery is best-effort.
        }
    }

    private void OnWindowStateChanged(object? sender, EventArgs e)
    {
        if (WindowState == WindowState.Minimized)
        {
            Hide();
            return;
        }

        lastNonMinimizedState = WindowState;
        bool isMaximized = WindowState == WindowState.Maximized;
        MaximizeGlyph.Visibility = isMaximized ? Visibility.Collapsed : Visibility.Visible;
        RestoreGlyph.Visibility = isMaximized ? Visibility.Visible : Visibility.Collapsed;
    }

    private void MinimizeWindow_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState.Minimized;

    private void RestoreFromTray()
    {
        Show();
        WindowState = lastNonMinimizedState;
        Activate();
    }

    internal void RestoreFromExternalActivation() =>
        RestoreFromTray();

    private void ToggleMaximizeWindow_Click(object sender, RoutedEventArgs e) =>
        WindowState = this.WindowState == System.Windows.WindowState.Maximized
            ? System.Windows.WindowState.Normal
            : System.Windows.WindowState.Maximized;

    private void CloseWindow_Click(object sender, RoutedEventArgs e) =>
        Close();

    protected override void OnClosed(EventArgs e)
    {
        trayIcon.Visible = false;
        trayIcon.Dispose();
        trayContextMenu.Dispose();
        trayAppIcon.Dispose();
        trayIconStream.Dispose();
        webViewHost.Child = null;
        blazorWebView.Dispose();
        base.OnClosed(e);
    }

    // In single-file publish mode the entry assembly is extracted to a temp
    // directory, so the default content root resolves next to the extracted
    // DLL instead of the executable. Point the file provider at wwwroot next
    // to the process exe (SensorOverlay pattern).
    private sealed class AppBlazorWebView : BlazorWebView
    {
        public override Microsoft.Extensions.FileProviders.IFileProvider CreateFileProvider(string contentRootDir)
        {
            string? applicationDirectory = Path.GetDirectoryName(Environment.ProcessPath);
            string contentRoot = applicationDirectory is null
                ? contentRootDir
                : Path.Combine(applicationDirectory, "wwwroot");
            return base.CreateFileProvider(contentRoot);
        }
    }
}
