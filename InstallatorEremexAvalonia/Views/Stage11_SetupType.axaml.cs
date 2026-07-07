using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace InstallatorEremexAvalonia.Views;

public partial class Stage11_SetupType : UserControl
{
    public Stage11_SetupType()
    {
        InitializeComponent();

        StandardRadio.IsCheckedChanged += (s, e) =>
        {
            if (StandardRadio.IsChecked == true)
                InfoBlock.BodyText = "AxxonNext v.5.5.2.5 будет установлен со стандартными настройками.";
        };

        CustomRadio.IsCheckedChanged += (s, e) =>
        {
            if (CustomRadio.IsChecked == true)
                InfoBlock.BodyText = "AxxonNext v.5.5.2.5 будет установлен с настройками, которые вы укажете.";
        };
    }

    private void Next_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage12();
        }
    }

    private void Prev_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage10();
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.CloseWindow();
        }
    }

    private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.BeginWindowDrag(e);
        }
    }
}