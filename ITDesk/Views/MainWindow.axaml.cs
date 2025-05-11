using Avalonia.Controls;
using FluentAvalonia.UI.Windowing;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

public partial class MainWindow : AppWindow
{
    public MainWindow()
    {
        InitializeComponent();
        SplashScreen = new ComplexSplashScreen();
        TitleBar.ExtendsContentIntoTitleBar = true;
        TitleBar.TitleBarHitTestType = TitleBarHitTestType.Complex;
        var mainviewmodel = new MainWindowViewModel();
        DataContext = mainviewmodel;
        ViewModelNavigator.Instance.Initialize(mainviewmodel);
    }
}