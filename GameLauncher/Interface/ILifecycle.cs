namespace GameLauncher.Interface;

public interface ILifecycle
{
    void OnActivated(); // 页面显示时触发
    void OnDeactivated(); // 页面切走时触发
}