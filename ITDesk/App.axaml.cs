using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Avalonia.Markup.Xaml;
using ITDesk.UserClasses;
using ITDesk.ViewModels;
using ITDesk.Views;
using ITDesk.DatabaseClasses;
using ITDesk.ResourceClasses;
using ITDesk.EventClasses;

namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// Class that handles the initialization and properties for the main application
/// </summary>
public partial class App : Application
{
    public static ITDeskContext Context { get; } = new ITDeskContext();
    public static UserManagement UserManagement { get; } = new UserManagement(Context);
    public static SessionManager SessionManager { get; } = new SessionManager();
    public static Authenticator Authenticator { get; } = new Authenticator();
    public static EventManager EventManager { get; } = new EventManager(Context);
    public static ResourceManager ResourceManager { get; } = new ResourceManager(Context);

    /// <summary>
    /// Initializes the application
    /// </summary>
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// Disables Avalonia data annotation validation and sets the main window
    /// When the application is initialized this method is called
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        //End of testing
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// Disables Avalonia data annotation validation
    /// </summary>
    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}