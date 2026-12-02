using CommunityToolkit.Mvvm.Input;

namespace GameLauncher.ViewModel.GamePage;

public partial class TheLegendOfZeidaPageViewModel : ViewModelBase
{
    [RelayCommand]
    private void GoBackToMainPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<MainViewModel>();
    }
}