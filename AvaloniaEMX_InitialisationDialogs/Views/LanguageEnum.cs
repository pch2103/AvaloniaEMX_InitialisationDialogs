using Eremex.AvaloniaUI.Controls.Common;
using System.ComponentModel.DataAnnotations;

namespace AvaloniaEMX_InitialisationDialogs.Views;

public enum LanguageEnum
{
    // The images assigned to the enumeration values below are placed 
    // in the ComboBoxTestSample/Images folder.
    // They have their "Build Action" properties set to "AvaloniaResource".
    [Image("avares://AvaloniaEMX_InitialisationDialogs/Assets/language.svg")]
    [Display(Name = "Русский (Россия)", Description = "Lang1")]
    LanguageItem1,

    [Image("avares://AvaloniaEMX_InitialisationDialogs/Assets/language.svg")]
    [Display(Name = "English (UK)", Description = "Lang2")]
    LanguageItem2,

    [Image("avares://AvaloniaEMX_InitialisationDialogs/Assets/language.svg")]
    [Display(Name = "简体中文", Description = "Lang3")]
    LanguageItem3,

    [Image("avares://AvaloniaEMX_InitialisationDialogs/Assets/language.svg")]
    [Display(Name = "Français", Description = "Lang4")]
    LanguageItem4,
    
    [Image("avares://AvaloniaEMX_InitialisationDialogs/Assets/language.svg")]
    [Display(Name = "Español", Description = "Lang5")]
    LanguageItem5
}