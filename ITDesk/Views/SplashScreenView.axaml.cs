using Avalonia.Controls;
using Avalonia.Threading;

namespace ITDesk.Views;

/// <summary>
/// Author: Khymari Sandy
/// Class that handles the code behind the splash screen view
/// </summary>
public partial class SplashScreenView : UserControl
{
    /// <summary>
    /// Constructor that initializes the splash screen view
    /// </summary>
    public SplashScreenView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Method that runs during the initialization of the app
    /// </summary>
    /// <returns>Task</returns>
    public async Task InitApp()
    {
        var start = DateTime.Now.Ticks;
        var time = start;
        var progressValue = 0;

        while ((time - start) < TimeSpan.TicksPerSecond)
        {
            progressValue++;
            Dispatcher.UIThread.Post(() => AppLoadingProgressBar.Value = progressValue);
            await Task.Delay(100);
            time = DateTime.Now.Ticks;
        }

        start = time;
        Dispatcher.UIThread.Post(() => AppLoadingTextBlock.Text = "Feeding the penguins...");
        var limit = TimeSpan.TicksPerSecond * 2.5;
        while ((time - start) < limit)
        {
            progressValue += 1;
            Dispatcher.UIThread.Post(() => AppLoadingProgressBar.Value = progressValue);
            await Task.Delay(150);
            time = DateTime.Now.Ticks;
        }

        Dispatcher.UIThread.Post(() => AppLoadingTextBlock.Text = "Bowing to the penguins...");

        while (progressValue < 85)
        {
            progressValue += 1;
            Dispatcher.UIThread.Post(() => AppLoadingProgressBar.Value = progressValue);
            await Task.Delay(10);
        }

        Dispatcher.UIThread.Post(() => AppLoadingTextBlock.Text = "The penguins are satisfied!");

        while (progressValue < 100)
        {
            progressValue += 1;
            Dispatcher.UIThread.Post(() => AppLoadingProgressBar.Value = progressValue);
            await Task.Delay(10);
        }
    }
}