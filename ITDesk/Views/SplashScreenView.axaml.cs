using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace ITDesk.Views;

public partial class SplashScreenView : UserControl
{
    public SplashScreenView()
    {
        InitializeComponent();
    }
    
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