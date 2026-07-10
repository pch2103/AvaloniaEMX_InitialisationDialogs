using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class Stage4_InstallingPackages : UserControl
{
    public Stage4_InstallingPackages()
    {
        InitializeComponent();
        RunLoading();
    }
    
    public async void RunLoading()
    {
        // Просто ждем 3 секунды, пока анимация крутится сама по себе
        await Task.Delay(4000);

        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage5();
        }
    }


}