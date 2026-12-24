using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Services;
using MovieRental.ViewModels;
namespace MovieRental.Controllers;
[Authorize(Roles = "Admin")]
public class GenreController(IMovieService s) : Controller {
 public async Task<IActionResult> Index() => View(await s.GetGenresAsync());
 public IActionResult Create() => View("Form", new Genre());
 public async Task<IActionResult> Edit(Guid id) => (await s.GetGenresAsync()).FirstOrDefault(g => g.Id == id) is { } g ? View("Form", g) : NotFound();
 [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Save([Bind("Id,Name")] Genre g) { if (!ModelState.IsValid) return View("Form", g); await s.SaveGenreAsync(g); return RedirectToAction(nameof(Index)); }
 [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Delete(Guid id) { if (!await s.DeleteGenreAsync(id)) TempData["Error"] = "Ce genre contient des films"; return RedirectToAction(nameof(Index)); }
}
[Authorize]
public class RentalController(IRentalService s, UserManager<ApplicationUser> users) : Controller {
 async Task<int> Cid() => await s.EnsureCustomerAsync((await users.GetUserAsync(User))!);
 [HttpGet("Rental/Louer/{movieId:int}")]
public IActionResult RetourApresConnexion(int movieId)
    => RedirectToAction("Details", "Movie", new { id = movieId });
 [HttpPost("Rental/Louer/{movieId:int}"), ValidateAntiForgeryToken]
 public async Task<IActionResult> Louer(int movieId) {
  var error = await s.RentAsync(users.GetUserId(User)!, movieId);
  if (error == null) return RedirectToAction(nameof(MesLocations));
  TempData["Error"] = error; return RedirectToAction("Details", "Movie", new { id = movieId });
 }
 public async Task<IActionResult> MesLocations() => View(await s.GetRentalHistoryAsync(await Cid()));
 public async Task<IActionResult> Details(int id) => await s.GetDetailsAsync(id, await Cid()) is { } r ? View(r) : NotFound();
}
[Authorize(Roles = "Admin")]
public class UserManagementController(UserManager<ApplicationUser> users) : Controller {
 public async Task<IActionResult> Index() => View(await users.Users.Select(u => new UserVm(u.Email, u.City)).ToListAsync());
}
