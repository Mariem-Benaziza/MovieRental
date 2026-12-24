# MovieRental

Application de location de films réalisée pendant les TP1 à TP3 du module *Frameworks de développement* (ASP.NET Core MVC).

Cette branche (`tp1-tp3`) contient le travail des TP1 à TP3. Le TP4 (architecture en couches, Identity) est sur la branche `tp4`.

## Ce que fait l'application

- **TP1 :** routage conventionnel et par attributs (`/Movie/released/2020/03`), ViewModel film + clients.
- **TP2 :** EF Core en Code First, CRUD des films et des genres, tri et pagination, un second DbContext pour la location.
- **TP3 :** clients et types d'abonnement, seed des données, location d'un film sur deux bases, avis clients dans MongoDB.

## Technologies

- .NET 10, ASP.NET Core MVC
- Entity Framework Core 10 avec SQL Server (2 bases)
- MongoDB pour les avis

| Base | Contenu | Contexte |
|------|---------|----------|
| `CinemaDb` | Films, genres | `CatalogDbContext` |
| `CinemaRentalDb` | Clients, abonnements, locations | `RentalDbContext` |
| MongoDB `CinemaReviewsDb` | Avis | `ReviewService` |

## Lancer le projet

Prérequis : SDK .NET 10, SQL Server, MongoDB sur le port 27017, et l'outil `dotnet-ef`.

1. Créer les bases :

   ```bash
   dotnet ef database update --context CatalogDbContext
   dotnet ef database update --context RentalDbContext
   ```

2. Démarrer :

   ```bash
   dotnet run
   ```

   L'application est sur http://localhost:5147.

Les chaînes de connexion sont dans `appsettings.json` : adaptez le nom du serveur SQL si besoin.

## Organisation du code

```
Controllers/    MovieController, GenreController, CustomerController (DbContext injecté)
Services/       RentalService (location sur deux bases), ReviewService (MongoDB)
Data/           les DbContext et le seed (genres.json)
Models/         entités
ViewModels/     objets envoyés aux vues
Migrations/     un dossier de migrations par contexte (Catalog, Rental)
```

## Commandes EF utiles

Avec deux contextes, l'option `--context` est obligatoire :

```bash
dotnet ef migrations add NomMigration --context CatalogDbContext --output-dir Migrations/Catalog
```
