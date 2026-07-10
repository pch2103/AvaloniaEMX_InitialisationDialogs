using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class Stage7_ConsentMetadata : UserControl
{
    public Stage7_ConsentMetadata()
    {
        InitializeComponent();

        NextButton.IsEnabled = ConsentCheck.IsChecked == true;

        ConsentCheck.PropertyChanged += (s, e) =>
        {
            if (e.Property.Name == "IsChecked")
                NextButton.IsEnabled = ConsentCheck.IsChecked == true;
        };
    }
    
    private void Next_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage8();
        }
    }
    
    private void Prev_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage6();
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