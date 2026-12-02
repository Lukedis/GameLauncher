using System;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace GameLauncher;

[RequiresUnreferencedCode(
    "Default implementation of ViewLocator involves reflection which may be trimmed away.",
    Url = "https://docs.avaloniaui.net/docs/concepts/view-locator")]

public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is null) return null;
        
        var name = param.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);

        var type = Type.GetType(name);
        
        if (type is null)
        {
            return new TextBlock 
            { 
                Text = $"No Corresponding View Found: {name}", 
                Foreground = Avalonia.Media.Brushes.Red,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };
        }
        
        var control = (Control)Activator.CreateInstance(type)!;
        
        control.DataContext = param;
        
        return control;
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}