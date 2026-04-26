namespace HeroArenaFinal.Models;

public static class AppSession
{
    public static Login? CurrentLogin { get; set; }
    public static Player? CurrentPlayer { get; set; }
}
