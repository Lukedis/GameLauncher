using CommunityToolkit.Mvvm.Input;

namespace GameLauncher.ViewModel.GamePage;

public partial class SettingPageViewModel : ViewModelBase
{
    [RelayCommand]
    private void GoBack()
    {
        MainWindowViewModel.Instance?.NavigationTo<MainViewModel>();
    }
}   