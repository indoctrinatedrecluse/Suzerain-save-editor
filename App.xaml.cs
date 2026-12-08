using Microsoft.Extensions.DependencyInjection;

namespace SuzerainSaveEditor;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new AppShell())
		{
			Title = "Suzerain Save Editor"
		};

#if WINDOWS
		window.HandlerChanged += (_, _) => SetWindowsTitleBarIcon(window);
#endif

		return window;
	}

#if WINDOWS
	private static void SetWindowsTitleBarIcon(Window window)
	{
		if (window.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
			return;

		using var iconStream = typeof(App).Assembly.GetManifestResourceStream("SuzerainSaveEditor.Resources.AppIcon.appicon.ico");
		if (iconStream == null) return;

		var iconPath = Path.Combine(FileSystem.CacheDirectory, $"appicon-{AppInfo.Current.VersionString}.ico");
		Directory.CreateDirectory(FileSystem.CacheDirectory);
		if (!File.Exists(iconPath))
		{
			using var iconFile = File.Create(iconPath);
			iconStream.CopyTo(iconFile);
		}

		var handle = WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);
		var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(handle);
		Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId).SetIcon(iconPath);
	}
#endif
}
