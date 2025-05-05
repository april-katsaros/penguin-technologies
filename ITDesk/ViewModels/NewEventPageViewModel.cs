using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.EventClasses;
using Task = ITDesk.EventClasses.Task;

namespace ITDesk.ViewModels;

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
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitEventCommand))] 
        private string? _location = string.Empty;
    [ObservableProperty, NotifyCanExecuteChangedFor(nameof(SubmitEventCommand))] 
        private string? _errorMessage = string.Empty;

    public ObservableCollection<string> AvailableTasks { get; } = new()
        { "Setup Task", "Repair Task", "Installation Task", "Maintenance Task" };
    
    public bool MaintenanceTaskSelected => SelectedTask == "Maintenance Task";
    public bool RemoteEventSelected => SelectedEventType == "Remote";

    public bool HasErrorMessage => !string.IsNullOrWhiteSpace(ErrorMessage);

    public ObservableCollection<string> MaintenanceTypeOptions { get; } = new()
        { "Apply ThermalPaste", "Deep Clean" };
    
    public ObservableCollection<string> AvailableEventTypes { get; } = new() { "Local", "Remote" };

    private bool CanSubmit()
    {
        bool validDescription = !string.IsNullOrWhiteSpace(Description);
        if (!RemoteEventSelected) return validDescription;
        bool validLocation = !string.IsNullOrWhiteSpace(_location); //Change to be google api later
        return validLocation && validDescription;
    }

    [RelayCommand (CanExecute = nameof(CanSubmit))]
    private void SubmitEvent()
    {
        Task t = CreateTask();
        if (RemoteEventSelected)
            SubmitRemoteEvent(t);
        else if (!RemoteEventSelected)
        {
            Event e = new Event(App.Context, App.SessionManager.ActiveUser.Id, t.Id, Description, "ToDo");
            try
            {
                App.EventManager.AddEvent(App.SessionManager.ActiveUser, e);
            }
            catch (Exception ev)
            {
                ErrorMessage = ev.Message;
            }
        }
    }

    private void SubmitRemoteEvent(Task t)
    {
        RemoteEvent e = new RemoteEvent(App.Context, App.SessionManager.ActiveUser.Id, t.Id, Description, Location, "ToDo");
        try
        {
            App.EventManager.AddEvent(App.SessionManager.ActiveUser, e);
        }
        catch (Exception ev)
        {
            ErrorMessage = ev.Message;
        }
    }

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

    private MaintainType GetMaintainType() => (MaintainType)Enum.Parse(typeof(MaintainType), SelectedMaintenanceType.Replace(" ", string.Empty));
    
    partial void OnSelectedTaskChanged(string value) => OnPropertyChanged(nameof(MaintenanceTaskSelected));
    partial void OnSelectedEventTypeChanged(string value) => OnPropertyChanged(nameof(RemoteEventSelected));
    partial void OnErrorMessageChanged(string value) => OnPropertyChanged(nameof(HasErrorMessage));
    partial void OnLocationChanged(string value) => OnPropertyChanged(nameof(Location));
    
}