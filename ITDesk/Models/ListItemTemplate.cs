using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ITDesk.Models;

public class ListItemTemplate
{
    public string Label { get; }
    public Type ModelType { get; }
    public StreamGeometry Icon { get; }
    public SolidColorBrush ThemeTextColour { get; }

    public ListItemTemplate(Type type, SolidColorBrush textColour)
    {
        ModelType = type;
        Label = Regex.Replace(type.Name.Replace("PageViewModel", string.Empty), "(?<!^)([A-Z])", " $1");
        
        Application.Current!.TryFindResource(Label.Replace(" ", string.Empty).ToLower(), out var res);
        Icon = (StreamGeometry)res;
        ThemeTextColour = textColour;
    }

    public ListItemTemplate(string label, Type type, SolidColorBrush textColour) {
        ModelType = type;
        Label = label;
        
        Application.Current!.TryFindResource(Label.Replace(" ", string.Empty).ToLower(), out var res);
        Icon = (StreamGeometry)res;
        ThemeTextColour = textColour;
    }
}