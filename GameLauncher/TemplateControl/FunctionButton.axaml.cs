using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace GameLauncher.TemplateControl;

public class FunctionButton : Button
{
    public static readonly StyledProperty<string> IconPathProperty = AvaloniaProperty.Register<FunctionButton, string>(
        nameof(IconPath));

    public string IconPath
    {
        get => GetValue(IconPathProperty);
        set => SetValue(IconPathProperty, value);
    }

    public static readonly StyledProperty<string> ButtonNameProperty = AvaloniaProperty.Register<FunctionButton, string>(
        nameof(ButtonName));

    public string ButtonName
    {
        get => GetValue(ButtonNameProperty);
        set => SetValue(ButtonNameProperty, value);
    }

    public FunctionButton()
    {
        IconPath = "\uf218";
        ButtonName = "NetWork";
    }
}