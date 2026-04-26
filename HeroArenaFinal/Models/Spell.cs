using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeroArenaFinal.Models;

[Table("Spell")]
public class Spell
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int Damage { get; set; }

    public string? Description { get; set; }

    public ICollection<HeroSpell> HeroSpells { get; set; } = new List<HeroSpell>();
}
