using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ITDesk.Models;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to store information about a list item in the navigation bar
/// </summary>
public class ListItemTemplate
{
    public string Label { get; }
    public Type ModelType { get; }
    public StreamGeometry Icon { get; }
    public SolidColorBrush ThemeTextColour { get; }

    /// <summary>
    /// Constructor for the list item that parses the label from the given type
    /// </summary>
    /// <param name="type">The type of the list item</param>
    /// <param name="textColour">The text colour of the chosen theme</param>
    public ListItemTemplate(Type type, SolidColorBrush textColour)
    {
        ModelType = type;
        Label = Regex.Replace(type.Name.Replace("PageViewModel", string.Empty), "(?<!^)([A-Z])", " $1");

        Application.Current!.TryFindResource(Label.Replace(" ", string.Empty).ToLower(), out var res);
        Icon = (StreamGeometry)res;
        ThemeTextColour = textColour;
    }

    /// <summary>
    /// Constructor for the list item that takes in a label
    /// </summary>
    /// <param name="label">The label of the list item</param>
    /// <param name="type">The type of the list item</param>
    /// <param name="textColour">The text colour of the chosen theme</param>
    public ListItemTemplate(string label, Type type, SolidColorBrush textColour)
    {
        ModelType = type;
        Label = label;

        Application.Current!.TryFindResource(Label.Replace(" ", string.Empty).ToLower(), out var res);
        Icon = (StreamGeometry)res;
        ThemeTextColour = textColour;
    }
}