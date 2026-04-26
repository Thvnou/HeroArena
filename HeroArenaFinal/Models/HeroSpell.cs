using System.ComponentModel.DataAnnotations.Schema;

namespace HeroArenaFinal.Models;

[Table("HeroSpell")]
public class HeroSpell
{
    [Column("HeroID")]
    public int HeroId { get; set; }

    [Column("SpellID")]
    public int SpellId { get; set; }

    public Hero Hero { get; set; } = null!;
    public Spell Spell { get; set; } = null!;
}
