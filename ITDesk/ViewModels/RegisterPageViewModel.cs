using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITDesk.UserClasses;
using ITDesk.EventClasses;
using ITDesk.Models;
using Task = ITDesk.EventClasses.Task;

namespace ITDesk.ViewModels;

/// <summary>
/// Author: Tin Tran
/// Viewmodel that controls the register view used for signing up
/// </summary>
public partial class RegisterPageViewModel : ViewModelBase
{

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterUserCommand))]
    private string? _username = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterUserCommand))]
    private string? _password = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterUserCommand))]
    private string? _errorMessage = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterUserCommand))]
    private string? _firstName = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterUserCommand))]
    private string? _lastName = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterUserCommand))]
    private string? _pronouns = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterUserCommand))]
    private DateTime _dateOfBirth = DateTime.SpecifyKind(DateTime.Now.AddYears(-18), DateTimeKind.Utc);

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RegisterUserCommand))]
    private string? _description = string.Empty;

    [ObservableProperty]
    private string? _selectedRole = "Client";

    [ObservableProperty]
    private SolidColorBrush _themeTextColour;

    public ObservableCollection<string> AvailableRoles { get; } = new() {
        "Client", "Employee", "Admin"
    };

    public ObservableCollection<string> AvailableSpecialties { get; } = new() {
        "Setup", "Repair", "Maintenance", "Installation"
    };

    [ObservableProperty]
    private ObservableCollection<string> _selectedSpecialties = new();

    public bool EmployeeSelected => SelectedRole == "Employee";

    /// <summary>
    /// Default constructor that sets the theme text colour
    /// </summary>
    public RegisterPageViewModel()
    {
        ThemeTextColour = ViewModelNavigator.Instance.GetTextColour();
    }

    /// <summary>
    /// Checks if the inputs for the register are valid
    /// </summary>
    /// <returns>True if the inputs are valid</returns>
    private bool _canSubmit()
    {
        bool validUsernameAndPassword = !string.IsNullOrWhiteSpace(Username)
        && !string.IsNullOrWhiteSpace(Password);
        bool validFirstAndLastName = !string.IsNullOrWhiteSpace(FirstName)
        && !string.IsNullOrWhiteSpace(LastName);
        bool validPronouns = !string.IsNullOrWhiteSpace(Pronouns);
        bool validDateOfBirth = DateOfBirth < DateTime.Now;
        bool validDescription = !string.IsNullOrWhiteSpace(Description);
        return
        validUsernameAndPassword &&
        validFirstAndLastName &&
        validPronouns &&
        validDateOfBirth &&
        validDescription;
    }

    public bool ErrorMessageExists => !string.IsNullOrWhiteSpace(ErrorMessage);

    /// <summary>
    /// The maximum date that can be selected
    /// </summary>
    [ObservableProperty]
    private DateTime _maxDate = DateTime.Now.AddYears(-18);

    /// <summary>
    /// Registers a new user
    /// </summary>
    [RelayCommand(CanExecute = nameof(_canSubmit))]
    private void RegisterUser()
    {
        try
        {
            User newUser = GetNewUser();
            App.UserManagement.AddNewUser(newUser);
            (byte[] hash, byte[] salt) hashedPassword = App.Authenticator.HashPassword(Password);
            Password password = new Password(newUser.Id, hashedPassword.hash, hashedPassword.salt);
            App.UserManagement.AddNewPassword(password);
            App.SessionManager.ActiveUser = newUser;
        }
        catch (ArgumentException e)
        {
            ErrorMessage = e.Message;
        }
    }

    /// <summary>
    /// Creates a new user based on the selected role
    /// </summary>
    /// <returns>Newly created user</returns>
    /// <exception cref="ArgumentException">Thrown if the role is not found</exception>
    private User GetNewUser()
    {
        User newUser = null!;
        switch (SelectedRole)
        {
            case "Client":
                newUser = new Client(
                    App.UserManagement.FindNextUserId("Client"),
                    Username, FirstName, LastName, Pronouns, DateOfBirth, Description
                    );
                break;
            case "Employee":
                List<Task> specialties = parseSelectedSpecialties();
                newUser = new Employee(
                    App.UserManagement.FindNextUserId("Employee"), Username, FirstName,
                    LastName, Pronouns, DateOfBirth, Description, specialties,
                    DateTimeListGenerator.GenerateWorkTimes(9, 0, 17, 0, DateTime.UtcNow.Year + 5), new List<Review>()
                    );
                break;
            case "Admin":
                newUser = new Admin(
                    App.UserManagement.FindNextUserId("Admin"), Username, FirstName, LastName,
                    Pronouns, DateOfBirth, Description
                    );
                break;
            default:
                throw new ArgumentException($"Role {SelectedRole} not found");
        }
        return newUser;
    }

    /// <summary>
    /// Parses the selected specialties into a list of tasks
    /// </summary>
    /// <returns>List of the parsed tasks</returns>
    private List<Task> parseSelectedSpecialties()
    {
        List<Task> specialties = new List<Task>();
        foreach (string specialty in SelectedSpecialties)
        {
            switch (specialty)
            {
                case "Setup":
                    specialties.Add(new SetupTask());
                    break;
                case "Repair":
                    specialties.Add(new RepairTask());
                    break;
                case "Maintenance":
                    specialties.Add(new MaintenanceTask(MaintainType.ApplyThermalPaste));
                    specialties.Add(new MaintenanceTask(MaintainType.DeepClean));
                    break;
                case "Installation":
                    specialties.Add(new InstallationTask());
                    break;
            }
        }
        return specialties;
    }

    /// <summary>
    /// Called when the error message changed.
    /// </summary>
    /// <param name="value">The new value</param>
    partial void OnErrorMessageChanged(string value)
    {
        OnPropertyChanged(nameof(ErrorMessageExists));
    }

    /// <summary>
    /// Called when the selected role changed to see if the employee is selected
    /// and updates the employee selected
    /// </summary>
    /// <param name="value">The new value</param>
    partial void OnSelectedRoleChanged(string value)
    {
        OnPropertyChanged(nameof(EmployeeSelected));
    }

}