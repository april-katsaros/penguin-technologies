using Avalonia.Controls;
using FluentAvalonia.UI.Windowing;
using ITDesk.Models;

namespace ITDesk.Views;

public partial class MainWindow : AppWindow
{
    public MainWindow()
    {
        InitializeComponent();
        SplashScreen = new ComplexSplashScreen();
        TitleBar.ExtendsContentIntoTitleBar = true;
        TitleBar.TitleBarHitTestType = TitleBarHitTestType.Complex;
    }
}