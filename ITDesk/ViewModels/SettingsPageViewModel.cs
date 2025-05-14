using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class SettingsPageViewModel : ViewModelBase
{
    [RelayCommand]
    private void ChangeTheme(string theme) => ViewModelNavigator.Instance.NavColourChanger(theme);
}