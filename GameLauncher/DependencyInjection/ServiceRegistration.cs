using System;
using GameLauncher.Services;
using GameLauncher.ViewModel;
using GameLauncher.ViewModel.GamePage;
using Microsoft.Extensions.DependencyInjection;

namespace GameLauncher.DependencyInjection;

public static class ServiceRegistration
{
    public static void RegisterCommonService(IServiceCollection collection)
    {
        collection.AddTransient<MainViewModel>();
        collection.AddTransient<CupHeadGamePageViewModel>();
        collection.AddTransient<MainWindowViewModel>();
        collection.AddTransient<LoadingPageViewModel>();
        collection.AddTransient<SuperMarioWorldPageViewModel>();
        collection.AddTransient<SuperMarioWorld2PageViewModel>();
        collection.AddTransient<DustForcePageViewModel>();
        collection.AddTransient<WildWoodsPageViewModel>();
        collection.AddTransient<TheLegendOfZeidaPageViewModel>();
        collection.AddTransient<SilkSongPageViewModel>();
        collection.AddTransient<SuperMeatBoyPageViewModel>();
        collection.AddTransient<SettingPageViewModel>();
        
        collection.AddSingleton<PageFactory>();
        collection.AddSingleton<Func<Type, ViewModelBase>>(x => type => type switch
        {
            _ when type == typeof(CupHeadGamePageViewModel) => x.GetRequiredService<CupHeadGamePageViewModel>(),
            _ when type == typeof(MainViewModel) => x.GetRequiredService<MainViewModel>(),
            _ when type == typeof(MainWindowViewModel) => x.GetRequiredService<MainWindowViewModel>(),
            _ when type == typeof(LoadingPageViewModel) => x.GetRequiredService<LoadingPageViewModel>(),
            _ when type == typeof(SuperMarioWorldPageViewModel) => x.GetRequiredService<SuperMarioWorldPageViewModel>(),
            _ when type == typeof(SuperMarioWorld2PageViewModel) => x.GetRequiredService<SuperMarioWorld2PageViewModel>(),
            _ when type == typeof(DustForcePageViewModel) => x.GetRequiredService<DustForcePageViewModel>(),
            _ when type == typeof(WildWoodsPageViewModel) => x.GetRequiredService<WildWoodsPageViewModel>(),
            _ when type == typeof(TheLegendOfZeidaPageViewModel) => x.GetRequiredService<TheLegendOfZeidaPageViewModel>(),
            _ when type == typeof(SilkSongPageViewModel) => x.GetRequiredService<SilkSongPageViewModel>(),
            _ when type == typeof(SuperMeatBoyPageViewModel) => x.GetRequiredService<SuperMeatBoyPageViewModel>(),
            _ when type == typeof(SettingPageViewModel) => x.GetRequiredService<SettingPageViewModel>(),
            _ => throw new InvalidOperationException($"Page of type {type.FullName} has no view model")
        });
    }
}