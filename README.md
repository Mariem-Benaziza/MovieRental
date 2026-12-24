# MovieRental

Application de location de films réalisée pendant les TP1 à TP4 du module *Frameworks de développement* (ASP.NET Core MVC).


## Ce que fait l'application

- Un visiteur consulte le catalogue de films et les avis.
- Un client inscrit loue un film disponible et retrouve ses locations dans « Mes locations ».
- L'administrateur gère les films, les genres et voit la liste des utilisateurs.

## Technologies

- .NET 10, ASP.NET Core MVC, Razor Pages (Identity)
- Entity Framework Core 10 avec SQL Server (3 bases)
- MongoDB pour les avis

| Base | Contenu | Contexte |
|------|---------|----------|
| `CinemaDb` | Films, genres | `CatalogDbContext` |
| `CinemaRentalDb` | Clients, abonnements, locations | `RentalDbContext` |
| `CinemaIdentityDb` | Comptes et rôles | `AppIdentityDbContext` |
| MongoDB `CinemaReviewsDb` | Avis | `ReviewRepository` |

## Lancer le projet

Prérequis : SDK .NET 10, SQL Server en local (instance par défaut), MongoDB sur le port 27017, et l'outil `dotnet-ef`.

1. Créer les bases :

   ```bash
   dotnet ef database update --context CatalogDbContext
   dotnet ef database update --context RentalDbContext
   dotnet ef database update --context AppIdentityDbContext
   ```

2. Définir le mot de passe de l'administrateur. Il n'est jamais versionné :

   ```bash
   dotnet user-secrets set "Admin:Password" "VotreMotDePasse1"
   ```

   Le mot de passe doit faire au moins 8 caractères, avec un chiffre et une majuscule.

3. Démarrer :

   ```bash
   dotnet run
   ```

   L'application est sur http://localhost:5147. Au premier démarrage, les rôles `Admin` et `Customer` et le compte `admin@movierental.local` sont créés.

Si votre SQL Server n'est pas l'instance locale par défaut, modifiez les chaînes de connexion dans `appsettings.json`.

## Organisation du code

```
Controllers/    contrôleurs MVC (aucun ne touche directement aux DbContext, sauf CustomerController du TP3)
Services/       logique métier et requêtes LINQ (MovieService, RentalService)
Repositories/   accès aux données (GenericRepository<T>, MovieRepository, ReviewRepository)
Data/           les DbContext et le seed (genres.json)
Models/         entités
ViewModels/     objets envoyés aux vues
Areas/Identity/ page d'inscription avec le champ Ville
Migrations/     un dossier de migrations par contexte (Catalog, Rental, Identity)
```

Règle suivie : **Controller → Service → Repository → DbContext**.

## Commandes EF utiles

Avec trois contextes, l'option `--context` est obligatoire :

```bash
dotnet ef migrations add NomMigration --context CatalogDbContext --output-dir Migrations/Catalog
```

N'utilisez pas `--no-build` juste après un `migrations add` : la nouvelle migration ne serait pas compilée et ne serait donc pas appliquée.
