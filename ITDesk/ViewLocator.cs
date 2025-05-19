using Avalonia.Controls;
using Avalonia.Controls.Templates;
using ITDesk.ViewModels;

namespace ITDesk;

/// <summary>
/// Combines the viewmodel with the view
/// </summary>
public class ViewLocator : IDataTemplate
{
    /// <summary>
    /// Builds the view
    /// </summary>
    /// <param name="param">Param</param>
    /// <returns>Control</returns>
    public Control? Build(object? param)
    {
        if (param is null)
            return null;

        var name = param.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
        var type = Type.GetType(name);

        if (type != null)
        {
            return (Control)Activator.CreateInstance(type)!;
        }

        return new TextBlock { Text = "Not Found: " + name };
    }

    /// <summary>
    /// Checks if the data is a viewmodel
    /// </summary>
    /// <param name="data">Data</param>
    /// <returns>True if the data is a viewmodel</returns>
    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}