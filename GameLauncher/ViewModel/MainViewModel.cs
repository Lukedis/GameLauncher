using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameLauncher.Interface;
using GameLauncher.ViewModel.GamePage;


namespace GameLauncher.ViewModel;

public partial class MainViewModel : ViewModelBase,ILifecycle
{
    #region Properties

    [ObservableProperty]
    private string _test = "Welcome to GameLauncher!";

    [ObservableProperty]
    private string _currentTime = "00:00 AM";

    #endregion

    #region Private Members

    // 计时器
    private DispatcherTimer? _timer;

    #endregion

    #region Constructor

    public MainViewModel()
    {
        InitTimer();
    }

    #endregion

    #region DispatcherTimer

    private void InitTimer()
    {
        // 初始化计时器
        _timer = new DispatcherTimer
        {
            // 设置间隔
            Interval =  TimeSpan.FromSeconds(1)
        };

        // 每一秒之后发生的事件
        _timer.Tick += (_, _) => UpdateTime();
    }
    
    private void UpdateTime()
    {
        CurrentTime = DateTime.Now.ToString("h:mm tt");
    }
    
    public void OnActivated()
    {
        UpdateTime();
        _timer?.Start();
    }

    public void OnDeactivated()
    {
        _timer?.Stop();
    }

    #endregion

    #region Commands

    [RelayCommand]
    private void NavigationToCupHeadGamePage()
    {
        MainWindowViewModel.Instance?.NavigationTo<CupHeadGamePageViewModel>();
    }

    [RelayCommand]
    private void NavigationToSuperMarioPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<SuperMarioWorldPageViewModel>();
    }
    
    [RelayCommand]
    private void NavigationToSuperMarioWorld2Page()
    {
        MainWindowViewModel.Instance?.NavigationTo<SuperMarioWorld2PageViewModel>();
    }
    
    [RelayCommand]
    private void NavigationToDustForcePage()
    {
        MainWindowViewModel.Instance?.NavigationTo<DustForcePageViewModel>();
    }

    [RelayCommand]
    private void NavigationToWildWoodsPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<WildWoodsPageViewModel>();
    }
    
    [RelayCommand]
    private void NavigationToTheLegendOfZeidaPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<TheLegendOfZeidaPageViewModel>();
    }

    [RelayCommand]
    private void NavigationToSilkSongPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<SilkSongPageViewModel>();
    }

    [RelayCommand]
    private void NavigationToSuperMeatBoyPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<SuperMeatBoyPageViewModel>();
    }
    
    [RelayCommand]
    private void NavigationToSettingPage()
    {
        MainWindowViewModel.Instance?.NavigationTo<SettingPageViewModel>();
    }
    

    [RelayCommand]
    private void CloseApplication()
    {
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
    }
    
    

    #endregion
}