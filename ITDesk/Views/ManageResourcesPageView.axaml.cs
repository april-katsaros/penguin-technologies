using System.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ITDesk.ResourceClasses;

namespace ITDesk.Views;

public partial class ManageResourcesPageView : UserControl
{
    public Resource? SelectedResource = null;
    public ManageResourcesPageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Gets the selected resource from the data grid
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void GetSelectedResource(object? sender, RoutedEventArgs e)
    {
        if (dg.SelectedItems.Count == 0) return;
        this.SelectedResource = (Resource)dg.SelectedItems[0];
        Console.WriteLine(SelectedResource);
    }
}