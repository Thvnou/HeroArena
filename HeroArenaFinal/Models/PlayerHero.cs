using System.ComponentModel.DataAnnotations.Schema;

namespace HeroArenaFinal.Models;

[Table("PlayerHero")]
public class PlayerHero
{
    [Column("PlayerID")]
    public int PlayerId { get; set; }

    [Column("HeroID")]
    public int HeroId { get; set; }

    public Player Player { get; set; } = null!;
    public Hero Hero { get; set; } = null!;
}
