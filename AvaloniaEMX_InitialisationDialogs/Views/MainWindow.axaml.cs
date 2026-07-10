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
    }
    public void ShowStage2()
    {
        MainContentControl.Content = new Stage2_InstallationType();
    }
    public void ShowStage3()
    {
        MainContentControl.Content = new Stage3_Components();
    }
    public void ShowStage4()
    {
        MainContentControl.Content = new Stage4_InstallingPackages();
    }
    
    public void ShowStage5()
    {
        MainContentControl.Content = new Stage5_Splash1();
    }
    
    public void ShowStage6()
    {
        MainContentControl.Content = new Stage6_License();
    }
    
    public void ShowStage7()
    {
        MainContentControl.Content = new Stage7_ConsentMetadata();
    }
    
    public void ShowStage8()
    {
        MainContentControl.Content = new Stage8_СalculationMetadata();
    }

    public void ShowStage9()
    {
        MainContentControl.Content = new Stage9_DiskSelection();
    }

    public void ShowStage10()
    {
        MainContentControl.Content = new Stage10_ComponentsSelection();
    }

    public void ShowStage11()
    {
        MainContentControl.Content = new Stage11_SetupType();
    }

    public void ShowStage12()
    {
        MainContentControl.Content = new Stage12_DomainJoin();
    }

    public void ShowStage13()
    {
        MainContentControl.Content = new Stage13_ParametersCheck();
    }

    public void ShowStage14()
    {
        MainContentControl.Content = new Stage14_InstallProgress();
    }

    public void ShowStage15()
    {
        MainContentControl.Content = new Stage15_InstallComplete();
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