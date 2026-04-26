using CommunityToolkit.Mvvm.Input;
using HeroArenaFinal.Data;
using HeroArenaFinal.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace HeroArenaFinal.ViewModels;

public class CombatViewModel : BaseViewModel
{
    private readonly Random _random = new();
    private EnemyCombatState? _enemy;
    private Hero? _playerHero;
    private int _playerCurrentHp;
    private int _enemyCurrentHp;
    private int _score;
    private bool _isCombatActive;
    private bool _showNewCombatButton;
    private double _enemyScaling = 1.1;
    private string _statusMessage = "Selectionne un hero dans l'onglet Heros puis lance un combat.";

    public ObservableCollection<Spell> PlayerSpells { get; } = new();
    public ObservableCollection<string> CombatLogs { get; } = new();

    public string PlayerHeroName => _playerHero?.Name ?? "Aucun hero";
    public string EnemyHeroName => _enemy?.Name ?? "Aucun ennemi";

    public int PlayerMaxHp => _playerHero?.Health ?? 1;
    public int EnemyMaxHp => _enemy?.MaxHealth ?? 1;

    public int PlayerCurrentHp
    {
        get => _playerCurrentHp;
        set => SetProperty(ref _playerCurrentHp, value);
    }

    public int EnemyCurrentHp
    {
        get => _enemyCurrentHp;
        set => SetProperty(ref _enemyCurrentHp, value);
    }

    public int Score
    {
        get => _score;
        set => SetProperty(ref _score, value);
    }

    public bool IsCombatActive
    {
        get => _isCombatActive;
        set => SetProperty(ref _isCombatActive, value);
    }

    public bool ShowNewCombatButton
    {
        get => _showNewCombatButton;
        set => SetProperty(ref _showNewCombatButton, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public RelayCommand StartCombatCommand { get; }
    public RelayCommand<Spell> CastSpellCommand { get; }
    public RelayCommand NewCombatCommand { get; }

    public CombatViewModel()
    {
        StartCombatCommand = new RelayCommand(StartCombat);
        CastSpellCommand = new RelayCommand<Spell>(CastSpell);
        NewCombatCommand = new RelayCommand(StartNewCombat);
    }

    private void StartCombat()
    {
        try
        {
            using var db = new AppDbContext();
            if (AppSession.CurrentPlayer is null)
            {
                StatusMessage = "Connecte-toi d'abord.";
                return;
            }

            var playerHero = db.PlayerHeroes
                .Include(ph => ph.Hero)
                .ThenInclude(h => h.HeroSpells)
                .ThenInclude(hs => hs.Spell)
                .Where(ph => ph.PlayerId == AppSession.CurrentPlayer.Id)
                .Select(ph => ph.Hero)
                .FirstOrDefault();

            if (playerHero is null)
            {
                StatusMessage = "Choisis un hero dans l'onglet Heros.";
                return;
            }

            _playerHero = playerHero;
            BuildPlayerSpellList(playerHero);
            PlayerCurrentHp = playerHero.Health;
            GenerateEnemy(db, playerHero.Id);

            CombatLogs.Clear();
            AddLog($"Combat demarre: {PlayerHeroName} VS {EnemyHeroName}");
            IsCombatActive = true;
            ShowNewCombatButton = false;
            StatusMessage = "Ton tour.";
            NotifyHeaderProperties();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur combat : {ex.Message}";
        }
    }

    private void CastSpell(Spell? spell)
    {
        if (!IsCombatActive || spell is null || _enemy is null)
        {
            return;
        }

        EnemyCurrentHp = Math.Max(0, EnemyCurrentHp - spell.Damage);
        AddLog($"{PlayerHeroName} lance {spell.Name} (-{spell.Damage} HP).");

        if (EnemyCurrentHp <= 0)
        {
            OnVictory();
            return;
        }

        EnemyTurn();
    }

    private void EnemyTurn()
    {
        if (_enemy is null || _playerHero is null)
        {
            return;
        }

        var enemySpell = _enemy.Spells[_random.Next(_enemy.Spells.Count)];
        PlayerCurrentHp = Math.Max(0, PlayerCurrentHp - enemySpell.Damage);
        AddLog($"{EnemyHeroName} utilise {enemySpell.Name} (-{enemySpell.Damage} HP).");

        if (PlayerCurrentHp <= 0)
        {
            IsCombatActive = false;
            ShowNewCombatButton = true;
            StatusMessage = "Defaite. Clique sur Nouveau combat.";
            AddLog("Tu as perdu ce combat.");
        }
    }

    private void OnVictory()
    {
        IsCombatActive = false;
        ShowNewCombatButton = true;
        Score++;
        StatusMessage = "Victoire. Clique sur Nouveau combat.";
        AddLog("Ennemi vaincu ! Score +1.");
    }

    private void StartNewCombat()
    {
        _enemyScaling += 0.1;
        StartCombat();
    }

    private void BuildPlayerSpellList(Hero playerHero)
    {
        PlayerSpells.Clear();
        foreach (var spell in playerHero.HeroSpells.Select(hs => hs.Spell).Take(4))
        {
            PlayerSpells.Add(spell);
        }
    }

    private void GenerateEnemy(AppDbContext db, int playerHeroId)
    {
        var possibleEnemies = db.Heroes
            .Include(h => h.HeroSpells)
            .ThenInclude(hs => hs.Spell)
            .Where(h => h.Id != playerHeroId)
            .ToList();

        if (possibleEnemies.Count == 0)
        {
            possibleEnemies = db.Heroes
                .Include(h => h.HeroSpells)
                .ThenInclude(hs => hs.Spell)
                .ToList();
        }

        var baseEnemy = possibleEnemies[_random.Next(possibleEnemies.Count)];
        _enemy = new EnemyCombatState
        {
            Name = baseEnemy.Name,
            MaxHealth = (int)Math.Ceiling(baseEnemy.Health * _enemyScaling),
            Spells = baseEnemy.HeroSpells
                .Select(hs => new EnemySpellSnapshot
                {
                    Name = hs.Spell.Name,
                    Damage = (int)Math.Ceiling(hs.Spell.Damage * 1.05)
                })
                .Take(4)
                .ToList()
        };

        EnemyCurrentHp = _enemy.MaxHealth;
        NotifyHeaderProperties();
    }

    private void NotifyHeaderProperties()
    {
        OnPropertyChanged(nameof(PlayerHeroName));
        OnPropertyChanged(nameof(EnemyHeroName));
        OnPropertyChanged(nameof(PlayerMaxHp));
        OnPropertyChanged(nameof(EnemyMaxHp));
    }

    private void AddLog(string message)
    {
        CombatLogs.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
    }

    private sealed class EnemyCombatState
    {
        public string Name { get; init; } = string.Empty;
        public int MaxHealth { get; init; }
        public List<EnemySpellSnapshot> Spells { get; init; } = new();
    }

    private sealed class EnemySpellSnapshot
    {
        public string Name { get; init; } = string.Empty;
        public int Damage { get; init; }
    }
}
