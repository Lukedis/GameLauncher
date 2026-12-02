using System;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace GameLauncher.ViewModel;

public partial class LoadingPageViewModel : ViewModelBase
{
    [ObservableProperty] private string _gameIconCode = "\xf11b"; 
    [ObservableProperty] private string _gameTitle = "Loading Game";
    [ObservableProperty] private string _gamePlatform = "UNKNOWN SYSTEM";
    [ObservableProperty] private string _loadingStatus = "LOADING SYSTEM...";

    // 加载时的任务
    private Func<Task>? _realLoadingTask;
    
    // 加载完成后的任务
    private Action? _onLoadingComplete;

    public void Initialize(string iconCode, string title, string platform, 
        Func<Task>? realLoadingTask,
        Action? onLoadingComplete)
    {
        GameIconCode = iconCode;
        GameTitle = title;
        GamePlatform = platform;
        _realLoadingTask = realLoadingTask;
        _onLoadingComplete = onLoadingComplete;

        
        Task.Run(StartLifecycleAsync);
    }
    private async Task StartLifecycleAsync()
    {
        try
        {
            // 【多线程锁死机制】先睡 150 毫秒，让主 UI 线程有充分的时间去渲染挂载 LoadingPageView
            await Task.Delay(150);

            // 1. 等待前端图标在中心淡入 (XAML 动画持续时间 0s ~ 1.3s)
            await Task.Delay(1300);
            
            UpdateStatus("VERIFYING LOCAL CORE REPOSITORY...");

            // 2. 等待文字推开、进度条浮现 (XAML 动画持续时间 1.3s ~ 2.5s)
            await Task.Delay(1200);

            // 3. 执行游戏主体文件检查
            if (_realLoadingTask is not null)
            {
                UpdateStatus("LAUNCHING EMULATOR ENVIRONMENT...");
                // 执行外部传进来的核心游戏启动代码（如解压、读文件）
                await _realLoadingTask();
            }
            else
            {
                UpdateStatus("PREPARING GRAPHICS COPROCESSOR BUFFER...");
                await Task.Delay(1000);
            }
            
            UpdateStatus("READY TO LAUNCH!");
            await Task.Delay(600); // 留 0.6 秒定格
            
            // 4. 切回主 UI 线程，安全地触发你刚才在 MainWindow 传进来的锦囊回调
            Dispatcher.UIThread.Post(() => _onLoadingComplete?.Invoke());
        }
        catch (Exception ex)
        {
            UpdateStatus($"BOOT ERROR: {ex.Message}");
        }
    }

    // 在ui线程上更新显示的状态
    private void UpdateStatus(string status) => Dispatcher.CurrentDispatcher.Post(() => LoadingStatus = status);
}