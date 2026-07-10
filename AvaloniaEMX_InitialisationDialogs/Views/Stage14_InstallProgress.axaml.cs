using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System.Threading.Tasks;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class Stage14_InstallProgress : UserControl
{
    public Stage14_InstallProgress()
    {
        InitializeComponent();
        StartInstallation();
    }

    private async void StartInstallation()
    {
        for (int i = 1; i <= 100; i++)
        {
            await Task.Delay(50);
            InstallProgressBar.Value = i;
        }

        await Task.Delay(500);

        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage15();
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