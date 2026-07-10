using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class Stage8_СalculationMetadata : UserControl
{
    public Stage8_СalculationMetadata()
    {
        InitializeComponent();

        // Авто-активация NextButton при изменении полей ввода
        DetectorsCount.PropertyChanged += OnInputChanged;
        DaysCount.PropertyChanged += OnInputChanged;
    }

    private void OnInputChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property.Name == "EditorValue")
        {
            TryAutoCalculate();
        }
    }

    private void TryAutoCalculate()
    {
        if (DetectorsCount.EditorValue != null && long.TryParse(DetectorsCount.EditorValue.ToString(), out long detectors) &&
            DaysCount.EditorValue != null && long.TryParse(DaysCount.EditorValue.ToString(), out long days))
        {
            long result = detectors * days;
            RequiredSpaceResult.EditorValue = $"{result} Гб";
            NextButton.IsEnabled = true;
        }
        else
        {
            NextButton.IsEnabled = false;
        }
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

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        if (VisualRoot is MainWindow mainWindow)
        {
            mainWindow.CloseWindow();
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
