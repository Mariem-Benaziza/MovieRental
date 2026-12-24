using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;

namespace MovieRental.Controllers
{
    // TP2 : contrôleur avec injection explicite du contexte
    public class GenreController : Controller
    {
        private readonly CatalogDbContext _db;

        public GenreController(CatalogDbContext db) => _db = db;

        public async Task<IActionResult> Index()
            => View(await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid) return View(genre);

            _db.Genres.Add(genre);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
