using System.Windows;
using HeroArenaFinal.ViewModels;

namespace HeroArenaFinal.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        DataContext = new LoginViewModel();
    }
}
