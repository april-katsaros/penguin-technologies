using Avalonia.Controls;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Input;
using ITDesk.UserClasses;

namespace ITDesk.ViewModels;

public partial class LoginPageViewModel : ViewModelBase
{
    [RelayCommand]
    private void LoginUser(string type)
    {
        if (type is null) return;
        switch (type)
        {
            case "Client":
            {
                App.SessionManager.LoginUser(new Client());
                Console.WriteLine("C");
                break;
            }
            case "Employee":
            {
                App.SessionManager.LoginUser(new Employee());
                Console.WriteLine("E");
                break;
            }
            case "Admin":
            {
                App.SessionManager.LoginUser(new Admin());
                Console.WriteLine("A");
                break;
            }
            case "Logout":
            {
                App.SessionManager.LogoutUser();
                Console.WriteLine("L");
                return;
            }
        }
        Console.WriteLine(App.SessionManager.ActiveUser.GetType().Name);
    }
}