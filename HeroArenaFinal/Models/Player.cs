using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeroArenaFinal.Models;

[Table("Player")]
public class Player
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Column("LoginID")]
    public int? LoginId { get; set; }

    public Login? Login { get; set; }

    public ICollection<PlayerHero> PlayerHeroes { get; set; } = new List<PlayerHero>();
}
