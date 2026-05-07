using Avalonia.Controls;
using Avalonia.Input;
using Eremex.AvaloniaUI.Controls.Common;

namespace InstallatorEremexAvalonia.Views;

public partial class MainWindow : MxWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    public void CloseWindow()
    {
        Close();
    }

    public void BeginWindowDrag(PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }
}