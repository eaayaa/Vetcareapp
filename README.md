# VetCareApp

ASP.NET Core 8 MVC · EF Core 8 Code First (SQL Server) · Bootstrap 5

## Lancer le projet
1. Ouvrir `VetCareApp.slnx` dans Visual Studio 2022 17.14 ou plus récent (SDK .NET 8).
2. Adapter `ConnectionStrings:DefaultConnection` dans `appsettings.json` si besoin (LocalDB par défaut).
3. La migration `InitialCreate` est incluse dans `Migrations/`. Console du Gestionnaire de packages : `Update-Database` (CLI : `dotnet ef database update`).
4. F5. Le jeu d'essai (2 vétérinaires, 2 propriétaires, 3 animaux, 3 consultations) s'insère au démarrage si la base est vide.

Le diagramme UML est dans `docs/UML.md` (Mermaid).
