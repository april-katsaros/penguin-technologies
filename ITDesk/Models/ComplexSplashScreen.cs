using Avalonia.Media;
using FluentAvalonia.UI.Windowing;
using ITDesk.Views;

namespace ITDesk.Models;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to create a custom splash screen
/// </summary>
public class ComplexSplashScreen : IApplicationSplashScreen
{
    /// <summary>
    /// Constructor for the custom splash screen
    /// Sets the splash screen view
    /// </summary>
    public ComplexSplashScreen()
    {
        SplashScreenContent = new SplashScreenView();
    }

    public string AppName => "";

    public IImage? AppIcon => null;

    public object SplashScreenContent { get; }

    public int MinimumShowTime => 0;

    /// <summary>
    /// Waits for the splash screen to finish its loading before showing the main window
    /// </summary>
    /// <param name="token">Used to indicate when an operation should be cancelled</param>
    /// <returns>Task</returns>
    public async Task RunTasks(CancellationToken token)
    {
        await ((SplashScreenView)SplashScreenContent).InitApp();
    }
}