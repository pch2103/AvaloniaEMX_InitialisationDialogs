using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;

namespace InstallatorEremexAvalonia.Views;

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

            radio.IsCheckedChanged += (s, e) => NextButton.IsEnabled = true;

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