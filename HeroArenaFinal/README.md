# HeroArena (WPF / .NET 8)

Application scolaire WPF en C# basee sur une architecture MVVM stricte.  
Le projet propose :
- un ecran de connexion avec mot de passe hash BCrypt,
- un ecran de parametres SQL Server,
- une interface principale avec onglets Heros / Spells / Combat,
- un acces BDD via Entity Framework Core et SQL Server.

## Prerequis

- Visual Studio 2022
- .NET 8 SDK
- SQL Server (ou LocalDB)

## Installation

1. Ouvrir la solution dans Visual Studio 2022.
2. Verifier que `HeroArenaFinal.csproj` cible bien `.NET 8`.
3. Restaurer les packages NuGet (`Build > Restore NuGet Packages`).
4. Lancer l'application.

## Initialisation BDD

1. Depuis l'ecran `Login`, ouvrir `Parametres`.
2. Renseigner la connection string SQL Server.
3. Cliquer sur `Tester la connexion`.
4. Cliquer sur `Initialiser la BDD`.

L'initialisation ajoute :
- 3 heros : Guerrier, Mage, Assassin
- 12 spells (4 spells par hero)
- 1 compte test admin (mot de passe hash BCrypt)

## Packages NuGet utilises

- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.Data.SqlClient`
- `BCrypt.Net-Next`
- `Microsoft.Extensions.Configuration.Json`
- `CommunityToolkit.Mvvm`

## Identifiants de test

- Username: `admin`
- Password: `password`

## Notes techniques

- Les styles et couleurs sont centralises dans `Resources/Styles.xaml`.
- La connection string est lue/ecrite dans `appsettings.json`.
- Aucun code-behind metier dans les vues (uniquement `InitializeComponent()` + affectation du `DataContext`).
