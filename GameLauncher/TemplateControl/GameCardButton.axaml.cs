using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.Converters;
using Avalonia.Media;

namespace GameLauncher.TemplateControl;

public class GameCardButton : Button
{
    public static readonly StyledProperty<string> GameNameProperty = AvaloniaProperty.Register<GameCardButton, string>(
        nameof(GameName));

    public string GameName
    {
        get => GetValue(GameNameProperty);
        set => SetValue(GameNameProperty, value);
    }

    public static readonly StyledProperty<IImage> GamePictureProperty = AvaloniaProperty.Register<GameCardButton, IImage>(
        nameof(GamePicture));

    [TypeConverter(typeof(BitmapTypeConverter))]
    public IImage GamePicture
    {
        get => GetValue(GamePictureProperty);
        set => SetValue(GamePictureProperty, value);
    }

    public GameCardButton()
    {
        GameName = "Maliao";
    }
    
}