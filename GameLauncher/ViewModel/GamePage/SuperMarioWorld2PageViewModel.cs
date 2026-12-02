using CommunityToolkit.Mvvm.Input;

namespace GameLauncher.ViewModel.GamePage;

public partial class SuperMarioWorld2PageViewModel : ViewModelBase
{
    [RelayCommand]
    private void GoBackMainPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<MainViewModel>();
    }
}