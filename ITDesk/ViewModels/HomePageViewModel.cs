using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ITDesk.Models;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle the information on the home page
/// </summary>
public partial class HomePageViewModel : ViewModelBase
{
    [ObservableProperty] private SolidColorBrush _themeTextColour;

    /// <summary>
    /// Default constructor that sets the theme text colour
    /// </summary>
    public HomePageViewModel()
    {
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }
}