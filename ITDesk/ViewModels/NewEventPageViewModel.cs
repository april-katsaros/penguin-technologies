using System.Collections.ObjectModel;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.EventClasses;
using ITDesk.Models;

using Task = ITDesk.EventClasses.Task;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to handle the information on the new event page view
/// </summary>
public partial class NewEventPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitEventCommand))]
    private string? _description = string.Empty;
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitEventCommand))]
    private string? _selectedTask = "Setup Task";
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitEventCommand))]
    private string? _selectedMaintenanceType = "Apply ThermalPaste";
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitEventCommand))]
    private string? _selectedEventType = "Local";
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitEventCommand)), NotifyCanExecuteChangedFor(nameof(UpdateAddressSuggestionsCommand))]
    private string? _location = string.Empty;
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitEventCommand))]
    private string? _errorMessage = string.Empty;
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitEventCommand))]
    private string? _selectedAddress = "None";

    private string? _lastSearch;

    [ObservableProperty] private SolidColorBrush _themeTextColour;
    public ObservableCollection<string> AvailableTasks { get; } = new()
        { "Setup Task", "Repair Task", "Installation Task", "Maintenance Task" };

    [ObservableProperty]
    private ObservableCollection<string> _addressSuggestions = new()
        { "None" };

    public bool ProperAddressSelected => SelectedAddress != "None" && !string.IsNullOrWhiteSpace(SelectedAddress);

    public bool MaintenanceTaskSelected => SelectedTask == "Maintenance Task";
    public bool RemoteEventSelected => SelectedEventType == "Remote";

    public bool HasErrorMessage => !string.IsNullOrWhiteSpace(ErrorMessage);

    public ObservableCollection<string> MaintenanceTypeOptions { get; } = new()
        { "Apply ThermalPaste", "Deep Clean" };

    public ObservableCollection<string> AvailableEventTypes { get; } = new() { "Local", "Remote" };

    /// <summary>
    /// Constructor for the new event page view model that initializes the theme text colour
    /// </summary>
    public NewEventPageViewModel()
    {
        _themeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }

    /// <summary>
    /// Checks if the submit event command can be executed
    /// </summary>
    /// <returns>True if the submit event command can be executed</returns>
    private bool CanSubmit()
    {
        bool validDescription = !string.IsNullOrWhiteSpace(Description);
        if (!RemoteEventSelected) return validDescription;
        return ProperAddressSelected && validDescription;
    }

    /// <summary>
    /// Creates the event and submits it
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private void SubmitEvent()
    {
        Task t = CreateTask();
        if (RemoteEventSelected)
            SubmitRemoteEvent(t);

        else if (!RemoteEventSelected)
        {
            Event e = new Event(App.Context, App.SessionManager.ActiveUser.Id, t.Id, Description, "ToDo");
            System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    await App.EventManager.AddEvent(App.SessionManager.ActiveUser, e);
                    ViewModelNavigator.Instance.NavigateTo(new ViewMyEventsPageViewModel());

                }
                catch (Exception ev)
                {
                    App.Context.Tasks.Remove(t);
                    App.Context.SaveChanges();
                    ErrorMessage = ev.Message;
                }
            });
        }
    }

    /// <summary>
    /// Submits the remote event and adds it to the database
    /// </summary>
    /// <param name="t">The task that will be associated with the event</param>
    private void SubmitRemoteEvent(Task t)
    {
        RemoteEvent e = new RemoteEvent(App.Context, App.SessionManager.ActiveUser.Id, t.Id, Description, SelectedAddress, "ToDo");
        System.Threading.Tasks.Task.Run(async () =>
        {
            try
            {
                await App.EventManager.AddEvent(App.SessionManager.ActiveUser, e);
                ViewModelNavigator.Instance.NavigateTo(new ViewMyEventsPageViewModel());
            }
            catch (Exception ev)
            {
                App.Context.Tasks.Remove(t);
                App.Context.SaveChanges();
                ErrorMessage = ev.Message;
            }
        });
    }

    /// <summary>
    /// Creates the task that will be associated with the event
    /// </summary>
    /// <returns>The created task</returns>
    private Task CreateTask()
    {
        Task task = SelectedTask switch
        {
            "Setup Task" => new SetupTask(),
            "Repair Task" => new RepairTask(),
            "Installation Task" => new InstallationTask(),
            "Maintenance Task" => new MaintenanceTask(GetMaintainType())
        };
        App.Context.Tasks.Add(task);
        App.Context.SaveChanges();
        return task;
    }

    /// <summary>
    /// Checks if the length of the location string is valid
    /// </summary>
    /// <returns>True if the length is valid</returns>
    private bool ValidLocationLength()
    {
        return !string.IsNullOrWhiteSpace(Location) && Location.Length > 8 && _lastSearch != Location;
    }

    /// <summary>
    /// Updates the address suggestions in real time
    /// </summary>
    /// <returns>Async task</returns>
    [RelayCommand(CanExecute = nameof(ValidLocationLength))]
    private async System.Threading.Tasks.Task UpdateAddressSuggestionsAsync()
    {
        _lastSearch = Location;
        try
        {
            var suggestions = await MapsApi.GetAutocompleteSuggestions(Location);
            var suggestionsList = suggestions
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            AddressSuggestions = new ObservableCollection<string>(suggestionsList);
            AddressSuggestions.Insert(0, "None");
        }
        catch (Exception ex)
        {
            ErrorMessage = "Failed to fetch suggestions.";
            Console.WriteLine(ex);
        }
    }

    /// <summary>
    /// Gets the maintain type needed to create a maintenance task
    /// </summary>
    /// <returns>The maintain type</returns>
    private MaintainType GetMaintainType() => (MaintainType)Enum.Parse(typeof(MaintainType), SelectedMaintenanceType.Replace(" ", string.Empty));

    // ***Partial methods that are called when a property changes***

    partial void OnSelectedTaskChanged(string? value) => OnPropertyChanged(nameof(MaintenanceTaskSelected));
    partial void OnSelectedEventTypeChanged(string? value) => OnPropertyChanged(nameof(RemoteEventSelected));
    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasErrorMessage));
    partial void OnSelectedAddressChanged(string? value)
    {
        OnPropertyChanged(nameof(ProperAddressSelected));
        Console.WriteLine($"Selected address: {value}");
    }
}