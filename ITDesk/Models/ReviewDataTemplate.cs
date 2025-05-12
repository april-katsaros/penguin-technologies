using CommunityToolkit.Mvvm.ComponentModel;

namespace ITDesk.Models;

public partial class ReviewDataTemplate : ObservableObject
{
    [ObservableProperty]
    private string _clientName;
    [ObservableProperty]
    private string _description;
    [ObservableProperty]
    private double _rating;
    [ObservableProperty]
    private string _employeeName;

    public ReviewDataTemplate(string clientName, string employeeName, double rating, string description)
    {
        ClientName = clientName;
        EmployeeName = employeeName;
        Rating = Math.Round(rating, 2);
        Description = description;
    }
}