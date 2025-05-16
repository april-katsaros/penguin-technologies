using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.Models;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle the information on the main window
/// </summary>
public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private StreamGeometry _sidePanelIcon;

    [ObservableProperty]
    private bool _isPaneOpen = false;

    [ObservableProperty]
    private ViewModelBase _activePage;

    [ObservableProperty] private string _navigationPlacement = "Left";

    [ObservableProperty]
    private ListItemTemplate? _selectedPage;

    [ObservableProperty]
    private SolidColorBrush _themeTextColour = new(Colors.White);

    [ObservableProperty]
    private SolidColorBrush _themeNavColour = new(Colors.White);

    public ObservableCollection<ListItemTemplate> Items { get; } = new();
    public ObservableCollection<ListItemTemplate> DefaultItems { get; } = new() { };

    [ObservableProperty]
    private IBrush _navColour = SolidColorBrush.Parse("#1e1e1e");

    [ObservableProperty]
    private IBrush _topColour = SolidColorBrush.Parse("#1e1e1e");

    [ObservableProperty]
    private IBrush _contentColour = SolidColorBrush.Parse("#2d2d2d");

    /// <summary>
    /// Toggles the visibility of side navigation pane
    /// </summary>
    [RelayCommand]
    private void ToggleSidePane()
    {
        IsPaneOpen = !IsPaneOpen;
        if (IsPaneOpen)
        {
            Application.Current!.TryFindResource("sidepanelopen", out var res);
            SidePanelIcon = (StreamGeometry)res;
        }
        else
        {
            Application.Current!.TryFindResource("sidepanelclose", out var res);
            SidePanelIcon = (StreamGeometry)res;
        }

    }

    /// <summary>
    /// Initializes the main window
    /// </summary>
    public MainWindowViewModel()
    {
        ActivePage = new HomePageViewModel();
        Application.Current!.TryFindResource("sidepanelclose", out var res);
        SidePanelIcon = (StreamGeometry)res;
        PanelItems();
        App.SessionManager.PropertyChanged += (s, e) =>
        {
            bool matches = e.PropertyName == nameof(App.SessionManager.ActiveUser);
            if (matches) PanelItems();
            // Goes back to home page when user is logged in
            SelectedPage = Items[0];
        };
    }

    /// <summary>
    /// Sets the correct content of the side panel depending on the user type
    /// </summary>
    public void PanelItems()
    {
        DefaultItems.Clear();
        Items.Clear();
        Items.Add(new ListItemTemplate(typeof(HomePageViewModel), ThemeNavColour));
        DefaultItems.Add(new ListItemTemplate(typeof(SettingsPageViewModel), ThemeNavColour));
        switch (App.SessionManager.ActiveUser)
        {
            case null:
                {
                    DefaultItems.Insert(0, new ListItemTemplate("Login Or Register", typeof(AuthenticationPageViewModel), ThemeNavColour));
                    return;
                }
            case Client:
                {
                    Items.Add(new ListItemTemplate(typeof(NewEventPageViewModel), ThemeNavColour));
                    Items.Add(new ListItemTemplate(typeof(ViewMyEventsPageViewModel), ThemeNavColour));
                    Items.Add(new ListItemTemplate(typeof(NewReviewPageViewModel), ThemeNavColour));
                    break;
                }
            case Employee:
                {
                    Items.Add(new ListItemTemplate(typeof(ViewEventsPageViewModel), ThemeNavColour));
                    Items.Add(new ListItemTemplate(typeof(ViewMyEventsPageViewModel), ThemeNavColour));
                    Items.Add(new ListItemTemplate(typeof(ManageResourcesPageViewModel), ThemeNavColour));
                    break;
                }
            case Admin:
                {
                    Items.Add(new ListItemTemplate(typeof(ViewEventsPageViewModel), ThemeNavColour));
                    Items.Add(new ListItemTemplate(typeof(ManageResourcesPageViewModel), ThemeNavColour));
                    //Add more when ready
                    break;
                }
        }
        Items.Add(new ListItemTemplate(typeof(ReviewsPageViewModel), ThemeNavColour));
        DefaultItems.Insert(0, new ListItemTemplate(typeof(ProfilePageViewModel), ThemeNavColour));
    }

    /// <summary>
    /// Handles the changes needed when the selected page changes
    /// </summary>
    /// <param name="value"></param>
    partial void OnSelectedPageChanged(ListItemTemplate? value)
    {
        if (value is null) return;
        var instance = Activator.CreateInstance(value.ModelType);
        if (instance is null) return;
        ViewModelNavigator.Instance.NavigateTo((ViewModelBase)instance);
    }
}