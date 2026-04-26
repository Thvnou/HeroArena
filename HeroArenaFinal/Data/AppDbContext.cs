using HeroArenaFinal.Models;
using Microsoft.EntityFrameworkCore;

namespace HeroArenaFinal.Data;

public class AppDbContext : DbContext
{
    public DbSet<Login> Logins => Set<Login>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Hero> Heroes => Set<Hero>();
    public DbSet<Spell> Spells => Set<Spell>();
    public DbSet<PlayerHero> PlayerHeroes => Set<PlayerHero>();
    public DbSet<HeroSpell> HeroSpells => Set<HeroSpell>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(ConnectionSettings.GetConnectionString());
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlayerHero>()
            .HasKey(ph => new { ph.PlayerId, ph.HeroId });

        modelBuilder.Entity<PlayerHero>()
            .HasOne(ph => ph.Player)
            .WithMany(p => p.PlayerHeroes)
            .HasForeignKey(ph => ph.PlayerId);

        modelBuilder.Entity<PlayerHero>()
            .HasOne(ph => ph.Hero)
            .WithMany(h => h.PlayerHeroes)
            .HasForeignKey(ph => ph.HeroId);

        modelBuilder.Entity<HeroSpell>()
            .HasKey(hs => new { hs.HeroId, hs.SpellId });

        modelBuilder.Entity<HeroSpell>()
            .HasOne(hs => hs.Hero)
            .WithMany(h => h.HeroSpells)
            .HasForeignKey(hs => hs.HeroId);

        modelBuilder.Entity<HeroSpell>()
            .HasOne(hs => hs.Spell)
            .WithMany(s => s.HeroSpells)
            .HasForeignKey(hs => hs.SpellId);
    }
}
