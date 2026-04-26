using CommunityToolkit.Mvvm.Input;
using HeroArenaFinal.Data;
using HeroArenaFinal.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace HeroArenaFinal.ViewModels;

public class HeroViewModel : BaseViewModel
{
    private Hero? _selectedHero;
    private string _statusMessage = string.Empty;

    public ObservableCollection<Hero> Heroes { get; } = new();
    public ObservableCollection<Spell> SelectedHeroSpells { get; } = new();

    public Hero? SelectedHero
    {
        get => _selectedHero;
        set
        {
            if (SetProperty(ref _selectedHero, value))
            {
                LoadSelectedHeroDetails();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public RelayCommand RefreshCommand { get; }
    public RelayCommand ChooseHeroCommand { get; }

    public HeroViewModel()
    {
        RefreshCommand = new RelayCommand(LoadHeroes);
        ChooseHeroCommand = new RelayCommand(ChooseHero);
        LoadHeroes();
    }

    private void LoadHeroes()
    {
        try
        {
            Heroes.Clear();
            using var db = new AppDbContext();
            var heroes = db.Heroes
                .Include(h => h.HeroSpells)
                .ThenInclude(hs => hs.Spell)
                .AsNoTracking()
                .ToList();

            foreach (var hero in heroes)
            {
                Heroes.Add(hero);
            }

            SelectedHero = Heroes.FirstOrDefault();
            StatusMessage = string.Empty;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur chargement heros : {ex.Message}";
        }
    }

    private void LoadSelectedHeroDetails()
    {
        SelectedHeroSpells.Clear();
        if (SelectedHero is null)
        {
            return;
        }

        var spells = SelectedHero.HeroSpells
            .Select(hs => hs.Spell)
            .OrderBy(s => s.Name)
            .Take(4)
            .ToList();

        foreach (var spell in spells)
        {
            SelectedHeroSpells.Add(spell);
        }
    }

    private void ChooseHero()
    {
        if (SelectedHero is null || AppSession.CurrentPlayer is null)
        {
            StatusMessage = "Connecte-toi et selectionne un hero.";
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var existingChoices = db.PlayerHeroes.Where(ph => ph.PlayerId == AppSession.CurrentPlayer.Id).ToList();
            if (existingChoices.Count > 0)
            {
                db.PlayerHeroes.RemoveRange(existingChoices);
            }

            db.PlayerHeroes.Add(new PlayerHero
            {
                PlayerId = AppSession.CurrentPlayer.Id,
                HeroId = SelectedHero.Id
            });

            db.SaveChanges();
            StatusMessage = $"Hero '{SelectedHero.Name}' assigne au joueur.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur choix hero : {ex.Message}";
        }
    }
}
