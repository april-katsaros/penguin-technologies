using ITDesk.ViewModels;

namespace ITDesk.Models;

public class ViewModelNavigator
{
    static ViewModelNavigator _instance;
    public static ViewModelNavigator Instance => _instance ??= new ViewModelNavigator();

    private ViewModelBase? lastView;

    private MainWindowViewModel _mainView;

    public void Initialize(MainWindowViewModel main)
    {
        _mainView = main;
    }

    public void NavigateTo(ViewModelBase view)
    {
        lastView = _mainView.ActivePage;
        _mainView.ActivePage = view;
    }

    public void GoBack()
    {
        if (lastView != null && lastView != _mainView)
        {
            lastView.Reload();
            _mainView.ActivePage = lastView;
        }
    }
}