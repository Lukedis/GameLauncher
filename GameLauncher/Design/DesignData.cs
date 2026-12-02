using System;
using GameLauncher.DependencyInjection;
using GameLauncher.ViewModel;
using GameLauncher.ViewModel.GamePage;
using Microsoft.Extensions.DependencyInjection;

namespace GameLauncher.Design;

public static class DesignData
{
    private static readonly IServiceProvider ServiceCollection;
    
    static DesignData()
    {
        var serviceCollection = new ServiceCollection();
        
        ServiceRegistration.RegisterCommonService(serviceCollection);
        
        ServiceCollection = serviceCollection.BuildServiceProvider();
    }
    
    public static MainWindowViewModel MainWindowViewModel
        => ServiceCollection.GetRequiredService<MainWindowViewModel>();
    
    public static CupHeadGamePageViewModel CupHeadGamePageViewModel
        => ServiceCollection.GetRequiredService<CupHeadGamePageViewModel>();
    
    public static SuperMarioWorldPageViewModel SuperMarioWorldPageViewModel
        => ServiceCollection.GetRequiredService<SuperMarioWorldPageViewModel>();
    
    public static MainViewModel MainViewModel
        => ServiceCollection.GetRequiredService<MainViewModel>();
    
    public static LoadingPageViewModel LoadingPageViewModel
        => ServiceCollection.GetRequiredService<LoadingPageViewModel>();
    
    public static SuperMarioWorld2PageViewModel SuperMarioWorld2PageViewModel
        => ServiceCollection.GetRequiredService<SuperMarioWorld2PageViewModel>();
}