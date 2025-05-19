using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle the information on the settings page view
/// </summary>
public partial class SettingsPageViewModel : ViewModelBase
{
    [ObservableProperty] private SolidColorBrush _themeTextColour;

    /// <summary>
    /// Changes the theme
    /// </summary>
    /// <param name="theme">The theme that will be switched to</param>
    [RelayCommand]
    private void ChangeTheme(string theme) => ViewModelNavigator.Instance.ThemeSwitcher(theme);

    /// <summary>
    /// Default constructor that sets the theme text colour
    /// </summary>
    public SettingsPageViewModel() => _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
}