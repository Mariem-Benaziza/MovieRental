using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Services;
using MovieRental.ViewModels;

namespace MovieRental.Controllers
{
    public class MovieController : Controller
    {
        private readonly CatalogDbContext _db;          // TP2 : catalogue (Movie, Genre)
        private readonly RentalDbContext _rentalDb;     // TP3 : liste des clients pour « Louer »
        private readonly IReviewService _reviews;       // TP3 : avis MongoDB
        private readonly IRentalService _rentalService; // TP3 : location sur deux bases

        public MovieController(CatalogDbContext db, RentalDbContext rentalDb,
                               IReviewService reviews, IRentalService rentalService)
        {
            _db = db;
            _rentalDb = rentalDb;
            _reviews = reviews;
            _rentalService = rentalService;
        }

        // ------------------------------------------------------------------
        // TP2 : liste des films lue depuis la base, avec le nom du genre (Include),
        // tri dynamique (sortOrder) et pagination (page, pageSize)
        // TP1 Q4 : routage par attribut
        // ------------------------------------------------------------------
        [Route("Movie")]
        [Route("Movie/Index")]
        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["GenreSortParm"] = sortOrder == "genre" ? "genre_desc" : "genre";

            var movies = _db.Movies.AsNoTracking().Include(m => m.Genre).AsQueryable();
            movies = sortOrder switch
            {
                "name_desc" => movies.OrderByDescending(m => m.Name),
                "genre" => movies.OrderBy(m => m.Genre!.Name),
                "genre_desc" => movies.OrderByDescending(m => m.Genre!.Name),
                _ => movies.OrderBy(m => m.Name)
            };

            pageSize = Math.Max(1, pageSize);
            var totalPages = Math.Max(1, (int)Math.Ceiling(await movies.CountAsync() / (double)pageSize));
            page = Math.Clamp(page, 1, totalPages);

            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;

            var items = await movies.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return View(items);
        }

        // ------------------------------------------------------------------
        // TP1 Q1-Q4 : /Movie/released/2020/03 ; month optionnel ;
        // year sur 4 chiffres, month entre 1 et 12
        // ------------------------------------------------------------------
        [Route("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year, int? month)
            => Content(month is null ? $"Films sortis en {year}" : $"Films sortis en {month:00}/{year}");

        // TP1 : données statiques
        private static readonly List<Customer> Tp1Customers = new()
        {
            new Customer { Id = 1, Name = "Customer 1" },
            new Customer { Id = 2, Name = "Customer 2" },
            new Customer { Id = 3, Name = "Customer 3" }
        };

        // TP1 Q5 : un film et la liste de ses clients via un ViewModel
        [Route("Movie/MovieCustomers")]
        public IActionResult MovieCustomers()
            => View(new MovieCustomerViewModel
            {
                Movie = new Movie { Id = 1, Name = "Movie 1" },
                Customers = Tp1Customers
            });

        // TP1 Q6 : client par son Id dans la liste statique
        [Route("Movie/CustomerDetails/{id:int}")]
        public IActionResult CustomerDetails(int id)
            => Content(Tp1Customers.FirstOrDefault(c => c.Id == id)?.Name ?? "Client introuvable");

        // ------------------------------------------------------------------
        // TP3 : détails = film (SQL Server) + avis et note moyenne (MongoDB)
        // ------------------------------------------------------------------
        public async Task<IActionResult> Details(int id)
        {
            var vm = await BuildDetailsAsync(id);
            return vm == null ? NotFound() : View(vm);
        }

        // TP3 : formulaire « Donner un avis »
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int id, [Bind(Prefix = "NewReview")] ReviewInputViewModel input)
        {
            if (!await _db.Movies.AnyAsync(m => m.Id == id)) return NotFound();
            if (!ModelState.IsValid) return View("Details", await BuildDetailsAsync(id, input));

            try
            {
                await _reviews.InsertAsync(new Review
                {
                    MovieId = id,
                    CustomerName = input.CustomerName,
                    Rating = input.Rating,
                    Comment = input.Comment,
                    Tags = input.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
                    Spoiler = input.Spoiler ? true : null,
                    Language = input.Language
                });
                TempData["ReviewSuccess"] = "Merci pour votre avis !";
            }
            catch (Exception e) when (e is TimeoutException or MongoException)
            {
                TempData["ReviewError"] = "Impossible d'enregistrer l'avis : MongoDB est indisponible.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // TP3 : louer un film (catalogue + location) via RentalService
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int id, int customerId)
        {
            var error = await _rentalService.RentAsync(id, customerId);
            if (error == null) TempData["RentSuccess"] = "Film loué avec succès.";
            else TempData["RentError"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        // ------------------------------------------------------------------
        // TP2 / TP3 : CRUD
        // ------------------------------------------------------------------
        public async Task<IActionResult> Create()
        {
            await LoadGenresAsync();
            return View(new Movie());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }
            movie.IsAvailable = true;   // TP3 : non saisi par l'utilisateur
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            await LoadGenresAsync(movie.GenreId);
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId,IsAvailable")] Movie movie)
        {
            if (id != movie.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }

            var existing = await _db.Movies.FindAsync(id);
            if (existing == null) return NotFound();
            existing.Name = movie.Name;
            existing.GenreId = movie.GenreId;
            existing.IsAvailable = movie.IsAvailable;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
            return movie == null ? NotFound() : View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ------------------------------------------------------------------
        private async Task<MovieDetailsViewModel?> BuildDetailsAsync(int id, ReviewInputViewModel? input = null)
        {
            var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return null;

            var vm = new MovieDetailsViewModel
            {
                Movie = movie,
                NewReview = input ?? new ReviewInputViewModel(),
                Customers = await _rentalDb.Customers.AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
                    .ToListAsync()
            };

            try
            {
                vm.Reviews = await _reviews.GetByMovieAsync(id);
                vm.AverageRating = await _reviews.GetAverageRatingAsync(id);
            }
            catch (Exception e) when (e is TimeoutException or MongoException)
            {
                vm.ReviewsError = "Les avis sont indisponibles (MongoDB ne répond pas).";
            }
            return vm;
        }

        // TP2 : liste déroulante des genres alimentée depuis le catalogue
        private async Task LoadGenresAsync(Guid? selected = null)
        {
            var genres = await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "Name", selected);
        }
    }
}
