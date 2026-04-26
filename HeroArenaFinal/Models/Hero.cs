using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeroArenaFinal.Models;

[Table("Hero")]
public class Hero
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int Health { get; set; }

    [MaxLength(255)]
    [Column("ImageURL")]
    public string? ImageUrl { get; set; }

    public ICollection<PlayerHero> PlayerHeroes { get; set; } = new List<PlayerHero>();
    public ICollection<HeroSpell> HeroSpells { get; set; } = new List<HeroSpell>();
}
