using BCrypt.Net;
using CommunityToolkit.Mvvm.Input;
using HeroArenaFinal.Data;
using HeroArenaFinal.Models;
using Microsoft.Data.SqlClient;

namespace HeroArenaFinal.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    private string _connectionString = ConnectionSettings.GetConnectionString();
    private string _statusMessage = string.Empty;

    public string ConnectionString
    {
        get => _connectionString;
        set => SetProperty(ref _connectionString, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public RelayCommand SaveConnectionStringCommand { get; }
    public RelayCommand TestConnectionCommand { get; }
    public RelayCommand InitializeDatabaseCommand { get; }

    public SettingsViewModel()
    {
        SaveConnectionStringCommand = new RelayCommand(SaveConnectionString);
        TestConnectionCommand = new RelayCommand(TestConnection);
        InitializeDatabaseCommand = new RelayCommand(InitializeDatabase);
    }

    private void SaveConnectionString()
    {
        try
        {
            ConnectionSettings.SaveConnectionString(ConnectionString);
            StatusMessage = "Connection string sauvegardee.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur de sauvegarde : {ex.Message}";
        }
    }

    private void TestConnection()
    {
        try
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            ConnectionSettings.SaveConnectionString(ConnectionString);
            StatusMessage = "Connexion SQL Server reussie.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Echec de connexion : {ex.Message}";
        }
    }

    private void InitializeDatabase()
    {
        try
        {
            ConnectionSettings.SaveConnectionString(ConnectionString);
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            var hasData = db.Heroes.Any() || db.Spells.Any() || db.Logins.Any();
            if (hasData)
            {
                StatusMessage = "La BDD est deja initialisee.";
                return;
            }

            var warriorSpells = new List<Spell>
            {
                new() { Name = "Coup d'epee", Damage = 18, Description = "Un coup puissant de melee." },
                new() { Name = "Bouclier fracassant", Damage = 14, Description = "Frappe avec le bouclier." },
                new() { Name = "Charge", Damage = 20, Description = "Charge violente sur l'ennemi." },
                new() { Name = "Cri de guerre", Damage = 12, Description = "Desoriente l'adversaire." }
            };

            var mageSpells = new List<Spell>
            {
                new() { Name = "Boule de feu", Damage = 22, Description = "Projectile de feu explosif." },
                new() { Name = "Eclair", Damage = 19, Description = "Arc electrique instantane." },
                new() { Name = "Givre mordant", Damage = 16, Description = "Rafale de glace." },
                new() { Name = "Nova arcane", Damage = 24, Description = "Onde de choc magique." }
            };

            var assassinSpells = new List<Spell>
            {
                new() { Name = "Backstab", Damage = 21, Description = "Attaque furtive critique." },
                new() { Name = "Shuriken", Damage = 15, Description = "Lame de jet rapide." },
                new() { Name = "Poison", Damage = 17, Description = "Lame empoisonnee." },
                new() { Name = "Danse des lames", Damage = 23, Description = "Combo ultra rapide." }
            };

            var warrior = new Hero { Name = "Guerrier", Health = 160, ImageUrl = "https://example.com/warrior.png" };
            var mage = new Hero { Name = "Mage", Health = 120, ImageUrl = "https://example.com/mage.png" };
            var assassin = new Hero { Name = "Assassin", Health = 130, ImageUrl = "https://example.com/assassin.png" };

            db.Heroes.AddRange(warrior, mage, assassin);
            db.Spells.AddRange(warriorSpells);
            db.Spells.AddRange(mageSpells);
            db.Spells.AddRange(assassinSpells);
            db.SaveChanges();

            var links = new List<HeroSpell>();
            links.AddRange(warriorSpells.Select(s => new HeroSpell { HeroId = warrior.Id, SpellId = s.Id }));
            links.AddRange(mageSpells.Select(s => new HeroSpell { HeroId = mage.Id, SpellId = s.Id }));
            links.AddRange(assassinSpells.Select(s => new HeroSpell { HeroId = assassin.Id, SpellId = s.Id }));

            db.HeroSpells.AddRange(links);

            var adminLogin = new Login
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password")
            };
            db.Logins.Add(adminLogin);
            db.SaveChanges();

            db.Players.Add(new Player
            {
                Name = "admin",
                LoginId = adminLogin.Id
            });
            db.SaveChanges();

            StatusMessage = "BDD initialisee avec succes (3 heros, 12 spells, admin).";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur d'initialisation : {ex.Message}";
        }
    }
}
