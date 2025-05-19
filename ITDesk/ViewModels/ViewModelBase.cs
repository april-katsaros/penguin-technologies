using CommunityToolkit.Mvvm.ComponentModel;

namespace ITDesk.ViewModels;

/// <summary>
/// Class that is the base for all view models
/// </summary>
public class ViewModelBase : ObservableObject
{
    public virtual void Reload() { }
}