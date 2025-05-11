using CommunityToolkit.Mvvm.ComponentModel;

namespace ITDesk.ViewModels;

public class ViewModelBase : ObservableObject
{
    public virtual void Reload() {}
}