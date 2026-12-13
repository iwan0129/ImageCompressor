using ImageCompressor.Services;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System.Windows;

namespace ImageCompressor;

public partial class App : System.Windows.Application
{
    private const string SingleInstanceMutexName = @"Local\ImageCompressor.SingleInstance";
    private const string ActivationEventName = @"Local\ImageCompressor.Activate";

    private ServiceProvider? serviceProvider;
    private Mutex? singleInstanceMutex;
    private EventWaitHandle? activationEvent;
    private Thread? activationListener;
    private bool ownsSingleInstanceMutex;
    private volatile bool isShuttingDown;

    public IServiceProvider Services => serviceProvider
        ?? throw new InvalidOperationException("Application services have not been initialized.");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        activationEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ActivationEventName);
        singleInstanceMutex = new Mutex(true, SingleInstanceMutexName, out ownsSingleInstanceMutex);

        if (!ownsSingleInstanceMutex)
        {
            activationEvent.Set();
            Shutdown();
            return;
        }

        ServiceCollection services = new();
        services.AddWindowsFormsBlazorWebView();
        services.AddSingleton<DroppedImageService>();
        serviceProvider = services.BuildServiceProvider();

        MainWindow = new MainWindow();
        MainWindow.Show();

        activationListener = new Thread(ListenForActivation)
        {
            IsBackground = true,
            Name = "Image Compressor activation listener"
        };
        activationListener.Start();
    }

    private void ListenForActivation()
    {
        while (true)
        {
            activationEvent!.WaitOne();

            if (isShuttingDown)
            {
                return;
            }

            Dispatcher.BeginInvoke(() =>
            {
                if (MainWindow is MainWindow window)
                {
                    window.RestoreFromExternalActivation();
                }
            });
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (ownsSingleInstanceMutex)
        {
            isShuttingDown = true;
            activationEvent?.Set();
            activationListener?.Join();
            singleInstanceMutex?.ReleaseMutex();
        }

        activationEvent?.Dispose();
        singleInstanceMutex?.Dispose();
        serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
