using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using GameLauncher.Interface;
using GameLauncher.Services;
using GameLauncher.View.GamePage;

namespace GameLauncher.ViewModel;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly PageFactory? _pageFactory;
    public static MainWindowViewModel? Instance { get; private set; }
    
    [ObservableProperty]
    private ViewModelBase _currentPage;

    public MainWindowViewModel(PageFactory pageFactory)
    {
        _pageFactory = pageFactory;
        
        Instance = this;
        
        var defaultPage = _pageFactory.GetPageViewModel<MainViewModel>();

        // 初始化计时器
        if (defaultPage is ILifecycle newLifecyclePage)
        {
            newLifecyclePage.OnActivated();
        }
        
        CurrentPage = defaultPage;
    }

    public void NavigationTo<T>() where T : ViewModelBase
    {
        if (_pageFactory is null) return;

        // 如果当前要被换掉的老页面实现了生命周期接口，通知它闭幕（关闭计时器）
        if (CurrentPage is ILifecycle oldLifecyclePage)
        {
            oldLifecyclePage.OnDeactivated();
        }
        
        var nextPage = _pageFactory!.GetPageViewModel<T>();
    
        // 如果即将登场的新页面实现了生命周期接口，通知它开幕（立刻强刷并开启计时器）
        if (nextPage is ILifecycle newLifecyclePage)
        {
            newLifecyclePage.OnActivated();
        }
    
        CurrentPage = nextPage;
    }
    
    public void NavigateToLoadingPage<TTargetViewModel>(
        string iconCode,
        string title,
        string platform,
        Func<Task>? realLoadingTask = null) where TTargetViewModel : ViewModelBase
    {
        if (_pageFactory is null) return;
        
        var loadingVm = _pageFactory.GetPageViewModel<LoadingPageViewModel>();
        
        CurrentPage = loadingVm;
        
        loadingVm.Initialize(
            iconCode,
            title,
            platform,
            realLoadingTask,
            onLoadingComplete: () => 
        {
            NavigationTo<TTargetViewModel>();
        });
    }
   
}