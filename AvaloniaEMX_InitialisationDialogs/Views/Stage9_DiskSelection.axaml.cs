using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class Stage9_DiskSelection : UserControl
{
    public Stage9_DiskSelection()
    {
        InitializeComponent();
        LoadDrives();
    }

    private void LoadDrives()
    {
        var drives = DriveInfo.GetDrives()
            .Where(d => d.IsReady && d.DriveType == DriveType.Fixed)
            .ToList();

        var systemDriveRoot = Path.GetPathRoot(Environment.SystemDirectory) ?? string.Empty;

        foreach (var drive in drives)
        {
            var isSystemDrive = drive.RootDirectory.FullName.Equals(systemDriveRoot, StringComparison.OrdinalIgnoreCase);
            var freeGB = drive.AvailableFreeSpace / (1024L * 1024 * 1024);
            var driveLabel = drive.Name.TrimEnd('\\');

            var radioText = isSystemDrive
                ? $"Local Disk ({driveLabel}) - Внимание: Обнаружена установленная операционная система!"
                : $"Local Disk ({driveLabel})";

            var drivePanel = new StackPanel
            {
                Orientation = Orientation.Vertical,
                Spacing = 2
            };

            var radio = new RadioButton
            {
                Content = radioText,
                Classes = { "Large" },
                GroupName = "DrivesDisk"
            };

            radio.IsCheckedChanged += (s, e) =>
            {
                if (s is RadioButton rb && rb.IsChecked != true) return;
                NextButton.IsEnabled = true;
                if (isSystemDrive)
                {
                    UserContentControl.Content = new WarningBlockView
                    {
                        HeaderText = "Внимание!",
                        BodyText = "Из-за большого объёма данных крайне не рекомендуется использовать системный диск для хранения данных"
                    };
                }
                else
                {
                    UserContentControl.Content = new InfoBlockView
                    {
                        HeaderText = "Диск выбран",
                        BodyText = "Выбранный диск подходит для хранения метаданных. Убедитесь, что на нём достаточно свободного места."
                    };
                }
            };

            var freeSpaceText = new TextBlock
            {
                Text = $"{freeGB} GB free",
                Classes = { "One-Subs-Regular" },
                Opacity = 0.6,
                Margin = new Thickness(24, 0, 0, 0)
            };

            drivePanel.Children.Add(radio);
            drivePanel.Children.Add(freeSpaceText);
            DrivesPanel.Children.Add(drivePanel);
        }

        UserContentControl.Content = new WarningBlockView
        {
            HeaderText = "Выберите диск",
            BodyText = "Не рекомендуется использовать системный диск для хранения метаданных. Выберите диск с достаточным объёмом свободного пространства."
        };
    }

    private void Next_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage10();
        }
    }

    private void Prev_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage8();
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