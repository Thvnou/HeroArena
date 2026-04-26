using Microsoft.Extensions.Configuration;
using System.IO;
using System.Text.Json;

namespace HeroArenaFinal.Data;

public static class ConnectionSettings
{
    private const string DefaultConnection = "Server=(localdb)\\MSSQLLocalDB;Database=ExerciceHero;Trusted_Connection=True;TrustServerCertificate=True;";
    private static readonly string ConfigPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
    private static string? _cachedConnectionString;

    public static string GetConnectionString()
    {
        if (!string.IsNullOrWhiteSpace(_cachedConnectionString))
        {
            return _cachedConnectionString;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        _cachedConnectionString = configuration.GetConnectionString("DefaultConnection") ?? DefaultConnection;
        return _cachedConnectionString;
    }

    public static void SaveConnectionString(string connectionString)
    {
        _cachedConnectionString = connectionString;

        var payload = new
        {
            ConnectionStrings = new
            {
                DefaultConnection = connectionString
            }
        };

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConfigPath, json);
    }
}
