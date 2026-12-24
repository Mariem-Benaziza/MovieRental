using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;

namespace MovieRental.Services
{
    public interface IRentalService
    {
        // Renvoie null si la location a réussi, sinon le message d'erreur à afficher
        Task<string?> RentAsync(int movieId, int customerId);
    }

    /// <summary>
    /// TP3 - Location d'un film : opération sur DEUX bases de données
    /// (Movie.IsAvailable dans le catalogue, nouvelle ligne Rental dans la location).
    /// Pas de transaction commune : on sécurise avec la concurrence optimiste
    /// (IsAvailable est un jeton de concurrence) et une compensation.
    /// </summary>
    public class RentalService : IRentalService
    {
        private readonly CatalogDbContext _catalog;
        private readonly RentalDbContext _rental;

        public RentalService(CatalogDbContext catalog, RentalDbContext rental)
        {
            _catalog = catalog;
            _rental = rental;
        }

        public async Task<string?> RentAsync(int movieId, int customerId)
        {
            var movie = await _catalog.Movies.FindAsync(movieId);
            if (movie == null) return "Film introuvable.";
            if (!movie.IsAvailable) return "Ce film n'est pas disponible.";

            if (!await _rental.Customers.AnyAsync(c => c.Id == customerId))
                return "Client introuvable.";

            // 1) Catalogue : UPDATE ... WHERE Id = @id AND IsAvailable = 1
            movie.IsAvailable = false;
            try
            {
                await _catalog.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return "Ce film vient d'être loué par un autre client.";
            }

            // 2) Location : nouvelle ligne Rental
            try
            {
                _rental.Rentals.Add(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow });
                await _rental.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Compensation : la 2e écriture a échoué, on rend le film disponible
                movie.IsAvailable = true;
                await _catalog.SaveChangesAsync();
                return "La location a échoué, le film est de nouveau disponible.";
            }

            return null;
        }
    }
}
