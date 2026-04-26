using System.Windows;
using HeroArenaFinal.ViewModels;

namespace HeroArenaFinal.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
