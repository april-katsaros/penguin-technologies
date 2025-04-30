using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ITDesk.UserClasses;
/// <summary>
/// Author: April Katsaros
/// This class deals with logging users in and out
/// </summary>
public class SessionManager : INotifyPropertyChanged {
    private User? _activeUser;

    public User? ActiveUser
    {
        get => _activeUser;
        set
        {
            _activeUser = value;
            OnPropertyChanged();
        }
    }

    public SessionManager() {
        ActiveUser = null;
    }

    /// <summary>
    /// Logs in a user by setting them as the active user
    /// </summary>
    /// <param name="user">user to be logged in</param>
    public void LoginUser(User user) {
        if (ActiveUser == null) {
            ActiveUser = user;
        }
    }

    /// <summary>
    /// Logs out a user by setting the active user to null
    /// </summary>
    public void LogoutUser() {
        if (ActiveUser != null) {
            ActiveUser = null;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        Console.WriteLine($"Changed: {propertyName}");
    }
}