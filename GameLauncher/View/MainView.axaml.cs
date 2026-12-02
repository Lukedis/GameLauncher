using System;
using Avalonia.Controls;
using Avalonia.Input;
using GameLauncher.TemplateControl;

namespace GameLauncher.View;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }
    

    private void TextBox_OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not TextBox textBox) return;
        
        var searchText = textBox.Text ?? string.Empty;
        
        var gameCardContainer = this.FindControl<StackPanel>("GameCardContainer");

        if (gameCardContainer != null)
        {
            FilterControl(gameCardContainer, searchText);
        }

    }
    private void FilterControl(StackPanel parent, string searchText)
    {
        var searchResults = 0;
        
        foreach (var child in parent.Children)
        {
            if (child is not GameCardButton card)
                continue;

            var isMatch = string.IsNullOrWhiteSpace(searchText) || card.GameName.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase);
            
            card.IsVisible = isMatch;
            card.IsEnabled = isMatch;
            
            if (isMatch)
                searchResults++;
            
            Border.IsVisible = searchResults <= 0;
        }
        
        
    }
}