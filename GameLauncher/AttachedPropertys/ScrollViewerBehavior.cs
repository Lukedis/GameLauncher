using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace GameLauncher.AttachedPropertys;

public static class ScrollViewerBehavior
{
    public static readonly AttachedProperty<bool> ShiftWheelScrollProperty =
        AvaloniaProperty.RegisterAttached<object, ScrollViewer, bool>("ShiftWheelScroll");
    public static void SetShiftWheelScroll(ScrollViewer obj, bool value) => obj.SetValue(ShiftWheelScrollProperty, value);
    public static bool GetShiftWheelScroll(ScrollViewer obj) => obj.GetValue(ShiftWheelScrollProperty);

    static ScrollViewerBehavior()
    {
        // 使用 AddClassHandler 明确指定监听 ScrollViewer 类型，以及属性改变后的回调
        ShiftWheelScrollProperty.Changed.AddClassHandler<ScrollViewer>(OnShiftWheelScrollChanged);
    }
    
    private static void OnShiftWheelScrollChanged(ScrollViewer sender, AvaloniaPropertyChangedEventArgs e)
    {
        // 因为泛型限制，这里的 e.NewValue 需要强转一下类型
        if (e.NewValue is not bool isEnabled) return;
        
        if (isEnabled)
        {
            sender.PointerWheelChanged += ScrollViewer_PointerWheelChanged;
        }
        else
        {
            sender.PointerWheelChanged -= ScrollViewer_PointerWheelChanged;
        }
    }

    private static void ScrollViewer_PointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (sender is not ScrollViewer scrollViewer) return;

        // 拦截垂直滚轮的 Delta.Y，并将其加到水平滚动的 Offset.X 上
        var newX = scrollViewer.Offset.X - e.Delta.Y * 50; 
        scrollViewer.Offset = scrollViewer.Offset.WithX(newX);
        
        e.Handled = true; 
    }
}