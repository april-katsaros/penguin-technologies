using Avalonia.Media;
using ITDesk.ViewModels;

namespace ITDesk.Models;

public class ViewModelNavigator
{
    static ViewModelNavigator _instance;
    public static ViewModelNavigator Instance => _instance ??= new ViewModelNavigator();

    private ViewModelBase? lastView;

    private MainWindowViewModel _mainView;

    public void Initialize(MainWindowViewModel main)
    {
        _mainView = main;
    }

    public void NavigateTo(ViewModelBase view)
    {
        lastView = _mainView.ActivePage;
        _mainView.ActivePage = view;
    }

    public void GoBack()
    {
        if (lastView != null && lastView != _mainView)
        {
            lastView.Reload();
            _mainView.ActivePage = lastView;
        }
    }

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

    public void NavColourChanger(string theme)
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
        }

        //Needed to reload the settings page after a theme is selected
        _mainView.ActivePage = new SettingsPageViewModel();
    }
    
    public SolidColorBrush GetTextColour() => _mainView is null ? new (Colors.White): _mainView.ThemeTextColour ;
}