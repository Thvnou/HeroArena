using System.Windows;
using HeroArenaFinal.ViewModels;

namespace HeroArenaFinal.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        DataContext = new SettingsViewModel();
    }
}
