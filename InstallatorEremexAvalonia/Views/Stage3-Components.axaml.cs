using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Eremex.AvaloniaUI.Controls.TreeList;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.ComponentModel;

namespace InstallatorEremexAvalonia.Views;

public partial class Stage3_Components : UserControl
{
    public ObservableCollection<TreeItem> Items { get; set; } = new();
    public Stage3_Components()
    {
        InitializeComponent();
        
        // 2. Указываем, что данные нужно искать в этом же классе
        this.DataContext = this;

        // 3. Заполняем таблицу данными
        LoadData();
    }

    private void LoadData()
    {
        Items.Clear();

        // 1. Пререквизиты с дочерними пунктами
        Items.Add(new TreeItem 
        { 
            Components = "Пререквизиты", 
            Install = true, 
            Children = new ObservableCollection<TreeItem> 
            {
                new TreeItem { Components = "Microsoft Visual C++ Redistributable", State = "Установлено", Install = true, Children = null },
                new TreeItem { Components = " .NET Desktop Runtime 6.0", State = "Не установлен", Install = true, Children = null },
                new TreeItem { Components = "DirectX Runtime", State = "Установлено", Install = true, Children = null }
            }
        });

        // 2. Драйверы с дочерними пунктами
        Items.Add(new TreeItem 
        { 
            Components = "Драйверы", 
            Install = false, 
            Children = new ObservableCollection<TreeItem>
            {
                new TreeItem { Components = "Драйвер Guardant", State = "Не установлен", Install = false, Children = null },
                new TreeItem { Components = "Драйвер ключа защиты HASP", State = "Доступно обновление", Install = true, Children = null }
            }
        });

        // 3. Базовый продукт (без изменений)
        var baseProduct = new TreeItem 
        { 
            Components = "Базовый продукт", 
            Install = true, 
            Children = new ObservableCollection<TreeItem> 
            {
                new TreeItem { Components = "Axxon Detector Pack", State = "Доступно обновление", Install = true, Children = null },
                new TreeItem { Components = "Axxon Drivers Pack", State = "Доступно обновление", Install = true, Children = null },
                new TreeItem { Components = "AxxonNext", State = "Не установлен", Install = false, Children = null },
                new TreeItem { Components = "PluginPack", State = "Не установлен", Install = true, Children = null }
            }
        };
        Items.Add(baseProduct);

        // Разворачиваем дерево, чтобы увидеть новые пункты
        ComponentsList.ExpandAllNodes();
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage4();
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
    
    public class TreeItem
    {
        public string Components { get; set; }
        public string State { get; set; }
        public bool? Install { get; set; }
    
        public ObservableCollection<TreeItem>? Children { get; set; }
    
        // Свойство для проверки наличия детей
        public bool HasChildren => Children != null && Children.Count > 0;    }
}