using Avalonia.Controls;
using Avalonia.Input;
using Eremex.AvaloniaUI.Controls.Common;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public partial class MainWindow : MxWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public void ShowStage1()
    {
        MainContentControl.Content = new Stage1_LanguageSelect();
        ResetSizeToContent();
    }
    public void ShowStage2()
    {
        MainContentControl.Content = new Stage2_InstallationType();
        ResetSizeToContent();
    }
    public void ShowStage3()
    {
        MainContentControl.Content = new Stage3_Components();
        ResetSizeToContent();
    }
    public void ShowStage4()
    {
        MainContentControl.Content = new Stage4_InstallingPackages();
        ResetSizeToContent();
    }

    public void ShowStage5()
    {
        MainContentControl.Content = new Stage5_Splash1();
        ResetSizeToContent();
    }

    public void ShowStage6()
    {
        MainContentControl.Content = new Stage6_License();
        ResetSizeToContent();
    }

    public void ShowStage7()
    {
        MainContentControl.Content = new Stage7_ConsentMetadata();
        ResetSizeToContent();
    }

    public void ShowStage8()
    {
        MainContentControl.Content = new Stage8_СalculationMetadata();
        ResetSizeToContent();
    }

    public void ShowStage9()
    {
        MainContentControl.Content = new Stage9_DiskSelection();
        ResetSizeToContent();
    }

    public void ShowStage10()
    {
        MainContentControl.Content = new Stage10_ComponentsSelection();
        ResetSizeToContent();
    }

    public void ShowStage11()
    {
        MainContentControl.Content = new Stage11_SetupType();
        ResetSizeToContent();
    }

    public void ShowStage12()
    {
        MainContentControl.Content = new Stage12_DomainJoin();
        ResetSizeToContent();
    }

    public void ShowStage13()
    {
        MainContentControl.Content = new Stage13_ParametersCheck();
        ResetSizeToContent();
    }

    public void ShowStage14()
    {
        MainContentControl.Content = new Stage14_InstallProgress();
        ResetSizeToContent();
    }

    public void ShowStage15()
    {
        MainContentControl.Content = new Stage15_InstallComplete();
        ResetSizeToContent();
    }

    private void ResetSizeToContent()
    {
        // Принудительный сброс SizeToContent для корректного пересчёта размера окна
        // после ручного перетаскивания окна (которое ломает автоматический ресайз)
        SizeToContent = SizeToContent.Manual;
        SizeToContent = SizeToContent.WidthAndHeight;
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
