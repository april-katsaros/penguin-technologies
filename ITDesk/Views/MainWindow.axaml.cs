using Avalonia.Controls;
using FluentAvalonia.UI.Windowing;
using ITDesk.Models;
using ITDesk.ViewModels;

namespace ITDesk.Views;

/// <summary>
/// Author: Khymari Sandy
/// Class that handles the code behind the main window view
/// </summary>
public partial class MainWindow : AppWindow
{
    /// <summary>
    /// Constructor that initializes the main window
    /// Initializes the complex splash screen as well
    /// </summary>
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