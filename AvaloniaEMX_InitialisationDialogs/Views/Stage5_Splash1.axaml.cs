using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class Stage5_Splash1 : UserControl
{
    private DispatcherTimer? _dotTimer;
    private int _dotCount;

    public Stage5_Splash1()
    {
        InitializeComponent();
        StartProgressAnimation();
    }

    private void StartProgressAnimation()
    {
        _dotCount = 0;
        _dotTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _dotTimer.Tick += OnDotTick;
        _dotTimer.Start();

        Task.Delay(3000).ContinueWith(_ =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                _dotTimer?.Stop();
                StatusText.Text = "Готово к установке";
                NextButton.IsEnabled = true;
            });
        });
    }

    private void OnDotTick(object? sender, EventArgs e)
    {
        _dotCount = (_dotCount % 3) + 1;
        StatusText.Text = "Подготовка к установке" + new string('.', _dotCount);
    }

    private void Next_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage6();
        }
    }
    
    private void Prev_Click(object? sender, RoutedEventArgs e)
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