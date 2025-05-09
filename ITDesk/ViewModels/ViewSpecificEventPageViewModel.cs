using CommunityToolkit.Mvvm.ComponentModel;
using ITDesk.Models;

namespace ITDesk.ViewModels;

public partial class ViewSpecificEventPageViewModel : ViewModelBase
{
    [ObservableProperty] private EventDataTemplate _currentEventTemplate;

    public ViewSpecificEventPageViewModel(EventDataTemplate currentEventTemplate)
    {
        _currentEventTemplate = currentEventTemplate;
    }
}