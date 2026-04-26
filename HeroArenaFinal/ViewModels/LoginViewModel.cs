using BCrypt.Net;
using CommunityToolkit.Mvvm.Input;
using HeroArenaFinal.Data;
using HeroArenaFinal.Models;
using HeroArenaFinal.Views;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace HeroArenaFinal.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _statusMessage = string.Empty;

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public RelayCommand LoginCommand { get; }
    public RelayCommand OpenSettingsCommand { get; }

    public LoginViewModel()
    {
        LoginCommand = new RelayCommand(Login);
        OpenSettingsCommand = new RelayCommand(OpenSettings);
    }

    private void Login()
    {
        try
        {
            using var db = new AppDbContext();
            var login = db.Logins.AsNoTracking().FirstOrDefault(l => l.Username == Username);
            if (login is null || !BCrypt.Net.BCrypt.Verify(Password, login.PasswordHash))
            {
                StatusMessage = "Identifiants invalides.";
                return;
            }

            var player = db.Players.FirstOrDefault(p => p.LoginId == login.Id);
            if (player is null)
            {
                player = new Player { Name = Username, LoginId = login.Id };
                db.Players.Add(player);
                db.SaveChanges();
            }

            AppSession.CurrentLogin = login;
            AppSession.CurrentPlayer = player;

            var mainWindow = new MainWindow();
            mainWindow.Show();

            var currentLoginWindow = Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();
            currentLoginWindow?.Close();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur de connexion BDD : {ex.Message}";
        }
    }

    private void OpenSettings()
    {
        var settingsWindow = new SettingsWindow();
        settingsWindow.ShowDialog();
    }
}
