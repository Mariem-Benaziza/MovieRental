using MovieRental.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MovieRental.ViewModels
{
    // TP3 : film (SQL Server) + avis et note moyenne (MongoDB) sur une même page
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = new Movie();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public double? AverageRating { get; set; }
        public string? ReviewsError { get; set; }           // MongoDB indisponible
        public List<SelectListItem> Customers { get; set; } = new List<SelectListItem>();   // pour « Louer »
        public ReviewInputViewModel NewReview { get; set; } = new ReviewInputViewModel();
    }
}
