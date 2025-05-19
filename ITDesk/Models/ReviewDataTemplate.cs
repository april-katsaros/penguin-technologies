using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ITDesk.Models;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to store information about a review
/// </summary>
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

    /// <summary>
    /// Constructor for the review data template
    /// </summary>
    /// <param name="clientName">The name of the client</param>
    /// <param name="employeeName">The name of the employee</param>
    /// <param name="rating">The rating of the review</param>
    /// <param name="description">The description of the review</param>
    /// <param name="textColour">The text colour of the chosen theme</param>
    public ReviewDataTemplate(string clientName, string employeeName, double rating, string description, SolidColorBrush textColour)
    {
        ClientName = clientName;
        EmployeeName = employeeName;
        Rating = Math.Round(rating, 2);
        Description = description;
        _themeTextColour = textColour;
    }
}