# Avalonia 游戏启动器（GameLauncher）(未完成...)

基于 **Avalonia 12 + .NET 10** 的桌面游戏启动器：PS5 风格的主机界面，横向滚动的游戏卡片、
游戏详情页、顶部状态栏与底部功能坞，页面切换和卡片入场都用 XAML 动画实现。

## 截图

| 启动器主界面                                   | 游戏详情页                               |
|:----------------------------------------:|:-----------------------------------:|
| ![主界面](docs/screenshots/01-launcher.png) | ![详情](docs/screenshots/02-game.png) |

## 技术栈

C# / .NET 10 / Avalonia 12 / CommunityToolkit.Mvvm / Microsoft.Extensions.DependencyInjection

## 结构

```
GameLauncher/
├─ View/            主界面、加载页、8 个游戏详情页
├─ ViewModel/       MVVM 视图模型（CommunityToolkit 源生成器）
├─ TemplateControl/ GameCardButton、FunctionButton 等自定义控件
├─ Style/           全局样式
├─ Wallpaper/       各游戏封面与壁纸
└─ Services/        PageFactory 页面工厂
```

## 运行

```powershell
dotnet build .\GameLauncher.sln
dotnet run --project .\GameLauncher
```
