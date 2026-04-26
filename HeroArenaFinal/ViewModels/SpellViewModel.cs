using CommunityToolkit.Mvvm.Input;
using HeroArenaFinal.Data;
using HeroArenaFinal.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace HeroArenaFinal.ViewModels;

public class SpellViewModel : BaseViewModel
{
    private HeroFilterItem? _selectedHeroFilter;
    private string _statusMessage = string.Empty;

    public ObservableCollection<HeroFilterItem> HeroFilters { get; } = new();
    public ObservableCollection<SpellDisplayItem> Spells { get; } = new();

    public HeroFilterItem? SelectedHeroFilter
    {
        get => _selectedHeroFilter;
        set
        {
            if (SetProperty(ref _selectedHeroFilter, value))
            {
                LoadSpells();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public RelayCommand RefreshCommand { get; }

    public SpellViewModel()
    {
        RefreshCommand = new RelayCommand(LoadFiltersAndSpells);
        LoadFiltersAndSpells();
    }

    private void LoadFiltersAndSpells()
    {
        try
        {
            HeroFilters.Clear();
            HeroFilters.Add(new HeroFilterItem { HeroId = null, Name = "Tous les heros" });

            using var db = new AppDbContext();
            var heroes = db.Heroes.AsNoTracking().OrderBy(h => h.Name).ToList();
            foreach (var hero in heroes)
            {
                HeroFilters.Add(new HeroFilterItem { HeroId = hero.Id, Name = hero.Name });
            }

            SelectedHeroFilter ??= HeroFilters.FirstOrDefault();
            LoadSpells();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur chargement filtres : {ex.Message}";
        }
    }

    private void LoadSpells()
    {
        try
        {
            Spells.Clear();
            using var db = new AppDbContext();
            var query = db.HeroSpells
                .Include(hs => hs.Hero)
                .Include(hs => hs.Spell)
                .AsNoTracking()
                .AsQueryable();

            if (SelectedHeroFilter?.HeroId is int heroId)
            {
                query = query.Where(hs => hs.HeroId == heroId);
            }

            var results = query
                .Select(hs => new SpellDisplayItem
                {
                    Name = hs.Spell.Name,
                    Damage = hs.Spell.Damage,
                    Description = hs.Spell.Description ?? string.Empty,
                    HeroName = hs.Hero.Name
                })
                .OrderBy(s => s.HeroName)
                .ThenBy(s => s.Name)
                .ToList();

            foreach (var spell in results)
            {
                Spells.Add(spell);
            }

            StatusMessage = string.Empty;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur chargement spells : {ex.Message}";
        }
    }

    public class HeroFilterItem
    {
        public int? HeroId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class SpellDisplayItem
    {
        public string Name { get; set; } = string.Empty;
        public int Damage { get; set; }
        public string Description { get; set; } = string.Empty;
        public string HeroName { get; set; } = string.Empty;
    }
}
