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
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] 
    private StreamGeometry _sidePanelIcon;
    
    [ObservableProperty]
    private bool _isPaneOpen = false;

    [ObservableProperty] private string _navigationPlacement = "Bottom";
    
    [ObservableProperty]
    private ViewModelBase _activePage = new HomePageViewModel();
    
    [ObservableProperty]
    private ListItemTemplate? _selectedPage;

    public ObservableCollection<ListItemTemplate> Items { get; } = new();
    public ObservableCollection<ListItemTemplate> DefaultItems { get; } = new() { };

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

    public MainWindowViewModel()
    {
        Application.Current!.TryFindResource("sidepanelclose", out var res);
        SidePanelIcon = (StreamGeometry)res;
        PanelItems();
        App.SessionManager.PropertyChanged += (s, e) =>
        {
            bool matches = e.PropertyName == nameof(App.SessionManager.ActiveUser);
            Console.WriteLine($"this: {matches}");
            if (matches) PanelItems();
        };
    }
    
    public void PanelItems()
    {
        DefaultItems.Clear();
        Items.Clear();
        Items.Add(new ListItemTemplate(typeof(HomePageViewModel)));
        DefaultItems.Add(new ListItemTemplate(typeof(SettingsPageViewModel)));
        switch (App.SessionManager.ActiveUser)
        {
            case null:
            {
                DefaultItems.Insert(0, new ListItemTemplate(typeof(LoginPageViewModel)));
                return;
            }
            case Client:
            {
                Items.Add(new ListItemTemplate(typeof(NewEventPageViewModel)));
                break;
            }
            case Employee:
            {
                Items.Add(new ListItemTemplate(typeof(ViewEventsPageViewModel)));
                break;
            }
            case Admin:
            {
                Items.Add(new ListItemTemplate(typeof(ViewEventsPageViewModel)));
                Items.Add(new ListItemTemplate(typeof(ManageResourcesPageViewModel)));
                //Add more when ready
                break;
            }
        };
        DefaultItems.Insert(0, new ListItemTemplate(typeof(ProfilePageViewModel)));
    }

    partial void OnSelectedPageChanged(ListItemTemplate? value)
    {
        if (value is null) return;
        var instance = Activator.CreateInstance(value.ModelType);
        if (instance is null) return;
        Console.WriteLine(ActivePage.GetType().Name);
        ActivePage = (ViewModelBase)instance;
        Console.WriteLine(ActivePage.GetType().Name);
    }
}

public class ListItemTemplate
{
    public string Label { get; }
    public Type ModelType { get; }
    public StreamGeometry Icon { get; }

    public ListItemTemplate(Type type)
    {
        ModelType = type;
        Label = Regex.Replace(type.Name.Replace("PageViewModel", string.Empty), "(?<!^)([A-Z])", " $1");
        
        Application.Current!.TryFindResource(Label.Replace(" ", string.Empty).ToLower(), out var res);
        Icon = (StreamGeometry)res;
    }
}