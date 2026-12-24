using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MongoDB.Driver;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.Services;
using MovieRental.ViewModels;

namespace MovieRental.Controllers;

[Authorize]   // no role here: roles are set on each admin action
public class MovieController(IMovieService s, IReviewRepository reviews) : Controller
{
    [AllowAnonymous, Route("Movie"), Route("Movie/Index")]
    public async Task<IActionResult> Index(string? sortOrder, int pageNumber = 1, int pageSize = 5)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["GenreSortParm"] = sortOrder == "genre" ? "genre_desc" : "genre";
        var (items, current, total) = await s.GetPageAsync(sortOrder, pageNumber, pageSize);
        ViewData["Page"] = current;
        ViewData["PageSize"] = pageSize;
        ViewData["TotalPages"] = total;
        return View(items);
    }

    // TP1 Q1-Q4 : /Movie/released/2020/03 ; month optionnel ;
    // year sur 4 chiffres, month entre 1 et 12
    [AllowAnonymous, Route("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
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
    [AllowAnonymous, Route("Movie/MovieCustomers")]
    public IActionResult MovieCustomers()
        => View(new MovieCustomerViewModel
        {
            Movie = new Movie { Id = 1, Name = "Movie 1" },
            Customers = Tp1Customers
        });

    // TP1 Q6 : client par son Id dans la liste statique
    [AllowAnonymous, Route("Movie/CustomerDetails/{id:int}")]
    public IActionResult CustomerDetails(int id)
        => Content(Tp1Customers.FirstOrDefault(c => c.Id == id)?.Name ?? "Client introuvable");

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id) =>
        await Build(id) is { } vm ? View(vm) : NotFound();

    // Return here after logging in from the review form
    [AllowAnonymous, HttpGet]
    public IActionResult AddReview(int id) => RedirectToAction(nameof(Details), new { id });

    // Any logged-in user can post a review
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int id, [Bind(Prefix = "NewReview")] ReviewInputViewModel i)
    {
        if (await s.GetAsync(id) == null) return NotFound();
        if (!ModelState.IsValid) return View("Details", await Build(id, i));

        await reviews.InsertAsync(new Review
        {
            MovieId = id,
            CustomerName = i.CustomerName,
            Rating = i.Rating,
            Comment = i.Comment,
            Tags = i.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
            Spoiler = i.Spoiler ? true : null,
            Language = i.Language
        });
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin")]
    public Task<IActionResult> Create() => Form("Create", new Movie());

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie m)
    {
        if (!ModelState.IsValid) return await Form("Create", m);
        await s.SaveAsync(m);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id) =>
        await s.GetAsync(id) is { } m ? await Form("Edit", m) : NotFound();

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([Bind("Id,Name,GenreId,IsAvailable")] Movie m)
    {
        if (!ModelState.IsValid) return await Form("Edit", m);
        await s.SaveAsync(m);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id) =>
        await s.GetAsync(id) is { } m ? View(m) : NotFound();

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await s.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task<MovieDetailsViewModel?> Build(int id, ReviewInputViewModel? input = null)
    {
        var m = await s.GetAsync(id);
        if (m == null) return null;
        var vm = new MovieDetailsViewModel { Movie = m, NewReview = input ?? new() };
        try
        {
            vm.Reviews = await reviews.GetByMovieAsync(id);
            vm.AverageRating = await reviews.GetAverageRatingAsync(id);
        }
        catch (Exception e) when (e is TimeoutException or MongoException)
        {
            vm.ReviewsError = "Les avis sont indisponibles.";
        }
        return vm;
    }

    private async Task<IActionResult> Form(string view, Movie m)
    {
        ViewBag.Genres = new SelectList(await s.GetGenresAsync(), "Id", "Name", m.GenreId);
        return View(view, m);
    }
}