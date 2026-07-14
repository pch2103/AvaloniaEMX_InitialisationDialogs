using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Eremex.AvaloniaUI.Controls.Editors;
using Eremex.AvaloniaUI.Controls.Utils;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class Stage2_InstallationType : UserControl
{
    public Stage2_InstallationType()
    {
        InitializeComponent();
        OnInstallTypeChanged(null, null!);
    }

    private void OnInstallTypeChanged(object? sender, RoutedEventArgs e)
    {
        if (ServerClientRadio.IsChecked == true)
        {
            UserContentControl.Content = new InfoBlockView
            {
                HeaderText = "Сервер или клиент:",
                BodyText = "Выберите данную опцию, если только видеокамеры, IP-серверы или другие источники сигнала подключены к этому компьютеру. Данная конфигурация является наиболее распространённой и подходит для большинства сценариев использования."
            };
        }
        else if (FailoverRadio.IsChecked == true)
        {
            UserContentControl.Content = new InfoBlockView
            {
                HeaderText = "Отказоустойчивый сервер или клиент:",
                BodyText = "Данная опция позволяет объединить несколько серверов в кластер для обеспечения бесперебойной работы системы. При выходе из строя одного из серверов его нагрузка автоматически распределяется между остальными."
            };
        }
        else if (ClientOnlyRadio.IsChecked == true)
        {
            UserContentControl.Content = new InfoBlockView
            {
                HeaderText = "Клиент:",
                BodyText = "Выберите данную опцию, если на этом компьютере будет установлен только клиент AxxonNext для удалённого просмотра и управления без функций сервера. Серверная часть при этом может быть развёрнута на другом компьютере в локальной сети."
            };
        }
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage3();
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