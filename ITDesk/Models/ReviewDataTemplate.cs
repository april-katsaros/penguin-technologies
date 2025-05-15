using Avalonia.Media;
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

    [ObservableProperty]
    public SolidColorBrush _themeTextColour;

    public ReviewDataTemplate(string clientName, string employeeName, double rating, string description, SolidColorBrush textColour)
    {
        ClientName = clientName;
        EmployeeName = employeeName;
        Rating = Math.Round(rating, 2);
        Description = description;
        _themeTextColour = textColour;
    }
}