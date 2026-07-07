using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace InstallatorEremexAvalonia.Views;

public partial class Stage8_СalculationMetadata : UserControl
{
    public Stage8_СalculationMetadata()
    {
        InitializeComponent();
    }
    private void Next_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage9();
        }
    }
    
    private void Prev_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.ShowStage7();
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
    
    private void Calc_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        // Безопасно пытаемся распарсить текст из полей, используя EditorValue
        if (DetectorsCount.EditorValue != null && long.TryParse(DetectorsCount.EditorValue.ToString(), out long detectors) && 
            DaysCount.EditorValue != null && long.TryParse(DaysCount.EditorValue.ToString(), out long days))
        {
            // Выполняем умножение
            long result = detectors * days;

            // Записываем результат обратно через EditorValue
            RequiredSpaceResult.EditorValue = $"{result} Гб";

            NextButton.IsEnabled = true;
        }
        else
        {
            // Если данные не введены или некорректны
            RequiredSpaceResult.EditorValue = "Ошибка ввода";
        }
    }
}