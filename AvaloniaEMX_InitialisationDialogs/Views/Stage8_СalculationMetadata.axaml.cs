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
            DaysCount.EditorValue != null && long.TryParse(DaysCount.EditorValue.ToString(), out long days) &&
            detectors > 0 && days > 0)
        {
            long result = detectors * days;
            RequiredSpaceResult.EditorValue = $"{result} Гб";
            NextButton.IsEnabled = true;
            UserContentControl.Content = new InfoBlockView
            {
                HeaderText = "Расчёт выполнен",
                BodyText = "Необходимое место рассчитано. Вы можете продолжить."
            };
        }
        else
        {
            RequiredSpaceResult.EditorValue = string.Empty;
            NextButton.IsEnabled = false;
            UserContentControl.Content = new ErrorBlockView
            {
                HeaderText = "Ошибка ввода",
                BodyText = "Проверьте правильность введённых значений. Количество детекторов и дней должно быть положительным числом."
            };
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
        if (DetectorsCount.EditorValue != null && long.TryParse(DetectorsCount.EditorValue.ToString(), out long detectors) &&
            DaysCount.EditorValue != null && long.TryParse(DaysCount.EditorValue.ToString(), out long days) &&
            detectors > 0 && days > 0)
        {
            long result = detectors * days;
            RequiredSpaceResult.EditorValue = $"{result} Гб";
            NextButton.IsEnabled = true;
            UserContentControl.Content = new InfoBlockView
            {
                HeaderText = "Расчёт выполнен",
                BodyText = "Необходимое место рассчитано. Вы можете продолжить."
            };
        }
        else
        {
            RequiredSpaceResult.EditorValue = "Ошибка ввода";
            UserContentControl.Content = new ErrorBlockView
            {
                HeaderText = "Ошибка ввода",
                BodyText = "Проверьте правильность введённых значений. Количество детекторов и дней должно быть положительным числом."
            };
        }
    }
}
