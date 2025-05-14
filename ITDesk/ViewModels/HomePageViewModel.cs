using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ITDesk.Models;

namespace ITDesk.ViewModels;

public partial class HomePageViewModel : ViewModelBase
{
    [ObservableProperty] private SolidColorBrush _themeTextColour;

    public HomePageViewModel()
    {
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }
}