using MovieRental.Data;
using MovieRental.Models;
using MongoDB.Driver;

namespace MovieRental.Repositories
{
    /// <summary>
    /// TP3 - Avis clients stockés dans MongoDB (collection "reviews").
    /// </summary>
    public class ReviewRepository : IReviewRepository
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewRepository(IMongoDatabase database, MongoDbSettings settings)
        {
            _reviews = database.GetCollection<Review>(settings.ReviewsCollection);
        }

        // Récupérer tous les avis d'un film
        public async Task<List<Review>> GetByMovieAsync(int movieId)
            => await _reviews.Find(r => r.MovieId == movieId)
                             .SortByDescending(r => r.CreatedAt)
                             .ToListAsync();

        // Insérer un avis
        public Task InsertAsync(Review review)
            => _reviews.InsertOneAsync(review);

        // Moyenne des notes (pipeline d'agrégation : $match puis $group / $avg)
        public async Task<double?> GetAverageRatingAsync(int movieId)
        {
            var result = await _reviews.Aggregate()
                .Match(r => r.MovieId == movieId)
                .Group(r => r.MovieId, g => new { Average = g.Average(r => r.Rating) })
                .FirstOrDefaultAsync();

            return result?.Average;
        }
    }
}

namespace MovieRental.Repositories
{
    public interface IReviewRepository
    {
        Task<List<MovieRental.Models.Review>> GetByMovieAsync(int movieId);
        Task InsertAsync(MovieRental.Models.Review review);
        Task<double?> GetAverageRatingAsync(int movieId);
    }
}
