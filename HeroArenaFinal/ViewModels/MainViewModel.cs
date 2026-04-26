namespace HeroArenaFinal.ViewModels;

public class MainViewModel : BaseViewModel
{
    public HeroViewModel HeroViewModel { get; } = new();
    public SpellViewModel SpellViewModel { get; } = new();
    public CombatViewModel CombatViewModel { get; } = new();
}
