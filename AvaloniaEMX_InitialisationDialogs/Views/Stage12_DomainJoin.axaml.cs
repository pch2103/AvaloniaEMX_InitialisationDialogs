using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class Stage12_DomainJoin : UserControl
{
    public Stage12_DomainJoin()
    {
        InitializeComponent();
        OnDomainOptionChanged(null, null!);
    }

    private void OnDomainOptionChanged(object? sender, RoutedEventArgs e)
    {
        if (CreateDomainRadio.IsChecked == true)
        {
            UserContentControl.Content = new InfoBlockView
            {
                HeaderText = "Создание нового домена",
                BodyText = "При создании нового домена сервер будет настроен как контроллер домена. Это позволит централизованно управлять учетными записями и политиками безопасности. Убедитесь, что у вас есть права администратора для выполнения этой операции."
            };
        }
        else if (JoinLaterRadio.IsChecked == true)
        {
            UserContentControl.Content = new InfoBlockView
            {
                HeaderText = "Включение в домен позднее",
                BodyText = "Вы сможете включить сервер в существующий домен после завершения установки. Для этого потребуется выполнить соответствующую настройку через Панель управления или скрипты. Данные сервера при этом не будут затронуты."
            };
        }
    }

    private void Next_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage13();
        }
    }

    private void Prev_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage11();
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