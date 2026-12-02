using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameLauncher.Interface;

namespace GameLauncher.ViewModel.GamePage;

public partial class CupHeadGamePageViewModel : ViewModelBase
{
    [ObservableProperty]
    private string? _timePlayed;
    
    [ObservableProperty]
    private string? _achievements;
    
    [RelayCommand]
    private void NavigationToCupHeadMainPage()
    {
        MainWindowViewModel.Instance!.NavigationTo<MainViewModel>();
    }
}