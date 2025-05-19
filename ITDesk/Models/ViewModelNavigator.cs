using Avalonia.Media;
using ITDesk.ViewModels;

namespace ITDesk.Models;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to navigate between views
/// </summary>
public class ViewModelNavigator
{
    static ViewModelNavigator _instance;
    public static ViewModelNavigator Instance => _instance ??= new ViewModelNavigator();

    private ViewModelBase? lastView;

    private MainWindowViewModel _mainView;

    /// <summary>
    /// Initializes the navigator
    /// </summary>
    /// <param name="main">The main window view model</param>
    public void Initialize(MainWindowViewModel main)
    {
        _mainView = main;
    }

    /// <summary>
    /// Navigates to a view
    /// </summary>
    /// <param name="view">The view to navigate to</param>
    public void NavigateTo(ViewModelBase view)
    {
        lastView = _mainView.ActivePage;
        _mainView.ActivePage = view;
    }

    /// <summary>
    /// Goes back to the last view
    /// </summary>
    public void GoBack()
    {
        if (lastView != null && lastView != _mainView)
        {
            lastView.Reload();
            _mainView.ActivePage = lastView;
        }
    }

    /// <summary>
    /// Gets the darkened colour of the given area
    /// </summary>
    /// <param name="area">The area to get the darkened colour of</param>
    /// <returns>IBrush</returns>
    /// <exception cref="ArgumentException">Thrown when the area is unknown</exception>
    public IBrush GetDarkened(string area)
    {
        switch (area)
        {
            case "Nav":
                {
                    return Darken(_mainView.NavColour);
                }
            case "Content":
                {
                    return Darken(_mainView.ContentColour);
                }
            case "Top":
                {
                    return Darken(_mainView.TopColour);
                }
        }
        throw new ArgumentException("Unknown area");
    }

    /// <summary>
    /// Applies a darkening effect to the given brush
    /// </summary>
    /// <param name="brush">IBrush</param>
    /// <returns>IBrush</returns>
    private IBrush Darken(IBrush brush)
    {
        if (brush is SolidColorBrush solid)
        {
            var colour = solid.Color;
            byte darken(byte c) => (byte)(c * (1 - 0.1));
            return new SolidColorBrush(Color.FromArgb(
                colour.A,
                darken(colour.R),
                darken(colour.G),
                darken(colour.B)));
        }
        return brush;
    }

    /// <summary>
    /// Changes the theme of the application
    /// </summary>
    /// <param name="theme">The theme chosen</param>
    public void ThemeSwitcher(string theme)
    {
        switch (theme)
        {
            case "DarkTheme":
                {
                    _mainView.NavColour = SolidColorBrush.Parse("#1e1e1e");
                    _mainView.ContentColour = SolidColorBrush.Parse("#2d2d2d");
                    _mainView.TopColour = SolidColorBrush.Parse("#1e1e1e");
                    _mainView.ThemeTextColour = SolidColorBrush.Parse("#FFFFFF");
                    _mainView.ThemeNavColour = SolidColorBrush.Parse("#FFFFFF");
                    break;
                }
            case "BlueTheme":
                {
                    _mainView.NavColour = SolidColorBrush.Parse("#323B88");
                    _mainView.ContentColour = SolidColorBrush.Parse("#507aaf");
                    _mainView.TopColour = SolidColorBrush.Parse("#323B88");
                    _mainView.ThemeTextColour = SolidColorBrush.Parse("#FFFFFF");
                    _mainView.ThemeNavColour = SolidColorBrush.Parse("#FFFFFF");
                    break;
                }
            case "SuperTheme":
                {
                    _mainView.NavColour = SolidColorBrush.Parse("#ff2c2c");
                    _mainView.ContentColour = SolidColorBrush.Parse("#89cff0");
                    _mainView.TopColour = SolidColorBrush.Parse("#ffee8c");
                    _mainView.ThemeTextColour = SolidColorBrush.Parse("#FFFFFF");
                    _mainView.ThemeNavColour = SolidColorBrush.Parse("#FFFFFF");
                    break;
                }
            case "PinkTheme":
                {
                    _mainView.NavColour = SolidColorBrush.Parse("#662C39");
                    _mainView.ContentColour = SolidColorBrush.Parse("#99606E");
                    _mainView.TopColour = SolidColorBrush.Parse("#662C39");
                    _mainView.ThemeTextColour = SolidColorBrush.Parse("#FFFFFF");
                    _mainView.ThemeNavColour = SolidColorBrush.Parse("#FFFFFF");
                    break;
                }
            case "ChocoMint":
                {
                    _mainView.NavColour = SolidColorBrush.Parse("#504136");
                    _mainView.TopColour = SolidColorBrush.Parse("#504136");
                    _mainView.ContentColour = SolidColorBrush.Parse("#689689");
                    _mainView.ThemeTextColour = SolidColorBrush.Parse("#000000");
                    _mainView.ThemeNavColour = SolidColorBrush.Parse("#FFFFFF");
                    break;
                }
            case "CottonCandy":
                {
                    _mainView.NavColour = SolidColorBrush.Parse("#EBC3DB");
                    _mainView.TopColour = SolidColorBrush.Parse("#E6E4CE");
                    _mainView.ContentColour = SolidColorBrush.Parse("#EDE3E9");
                    _mainView.ThemeTextColour = SolidColorBrush.Parse("#000000");
                    _mainView.ThemeNavColour = SolidColorBrush.Parse("#000000");
                    break;
                }
            case "Swamp":
                {
                    _mainView.NavColour = SolidColorBrush.Parse("#1E352F");
                    _mainView.TopColour = SolidColorBrush.Parse("#335145");
                    _mainView.ContentColour = SolidColorBrush.Parse("#BEDAD3");
                    _mainView.ThemeTextColour = SolidColorBrush.Parse("#000000");
                    _mainView.ThemeNavColour = SolidColorBrush.Parse("#FFFFFF");
                    break;
                }
            case "AshyCap":
                {
                    _mainView.NavColour = SolidColorBrush.Parse("#393646");
                    _mainView.TopColour = SolidColorBrush.Parse("#4F4557");
                    _mainView.ContentColour = SolidColorBrush.Parse("#6D5D6E");
                    _mainView.ThemeTextColour = SolidColorBrush.Parse("#F4EEE0");
                    _mainView.ThemeNavColour = SolidColorBrush.Parse("#F4EEE0");
                    break;
                }
            default:
                {
                    throw new ArgumentException("Unknown theme");
                }
        }

        //Needed to reload the settings page after a theme is selected
        _mainView.ActivePage = new SettingsPageViewModel();
    }

    /// <summary>
    /// Returns the text colour depending on the chosen theme
    /// </summary>
    /// <returns>SolidColorBrush</returns>
    public SolidColorBrush GetTextColour() => _mainView is null ? new(Colors.White) : _mainView.ThemeTextColour;
}