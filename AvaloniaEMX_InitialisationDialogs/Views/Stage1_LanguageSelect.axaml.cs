using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class Stage1_LanguageSelect : UserControl
{
    public Stage1_LanguageSelect()
    {
        InitializeComponent();
    }
    
    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage2();
        }
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.CloseWindow();
        }
    }
}