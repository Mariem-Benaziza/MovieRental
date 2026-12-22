using System.Text.Json;
using MovieRental.Models;
using Microsoft.EntityFrameworkCore;

namespace MovieRental.Data
{
    // Contexte du CATALOGUE (Movie, Genre) -> base CinemaDb
    public class CatalogDbContext : DbContext
    {
        public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
            : base(options) { }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();
        // TP3 : Customer appartient désormais au contexte de location (RentalDbContext)

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // Relation 1-N Genre -> Movies (API Fluent)
            // Restrict : on ne peut pas supprimer un genre qui contient encore des films
            mb.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            // IsAvailable sert de jeton de concurrence optimiste :
            // UPDATE ... WHERE Id = @id AND IsAvailable = 1 -> deux locations simultanées
            // du même film ne peuvent pas réussir toutes les deux.
            mb.Entity<Movie>()
                .Property(m => m.IsAvailable)
                .IsConcurrencyToken();

            // ---------------------------------------------------------------
            // TP3 : SEED du catalogue (genres depuis un fichier JSON)
            // ---------------------------------------------------------------
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
            var genres = JsonSerializer.Deserialize<List<Genre>>(
                             File.ReadAllText(path),
                             new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                         ?? new List<Genre>();

            mb.Entity<Genre>().HasData(genres);

            var action = Guid.Parse("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285");
            // NB : "var Science-fiction" (énoncé) n'est pas un identifiant C# valide -> scienceFiction
            var scienceFiction = Guid.Parse("3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c");

            mb.Entity<Movie>().HasData(
                new Movie { Id = 1, Name = "Inception", GenreId = scienceFiction, IsAvailable = true },
                new Movie { Id = 2, Name = "Gladiator", GenreId = action, IsAvailable = true },
                new Movie { Id = 3, Name = "Interstellar", GenreId = scienceFiction, IsAvailable = true });
        }
    }
}
