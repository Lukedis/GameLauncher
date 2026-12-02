using CommunityToolkit.Mvvm.Input;

namespace GameLauncher.ViewModel.GamePage;

public partial class WildWoodsPageViewModel : ViewModelBase
{
    [RelayCommand]
    private void GoBackToMainPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<MainViewModel>();
    }
}