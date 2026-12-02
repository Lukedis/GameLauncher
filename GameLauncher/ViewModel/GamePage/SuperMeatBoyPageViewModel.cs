using CommunityToolkit.Mvvm.Input;

namespace GameLauncher.ViewModel.GamePage;

public partial class SuperMeatBoyPageViewModel : ViewModelBase
{
    [RelayCommand]
    private void GoBackToMainPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<MainViewModel>();
    }
}