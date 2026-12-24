using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Models;
using MovieRental.Services;
namespace MovieRental.Controllers;
[Authorize(Roles = "Admin")]
public class CustomerController(ICustomerService s) : Controller {
 public async Task<IActionResult> Index() => View(await s.GetWithIncludeAsync());
 public async Task<IActionResult> IndexProjection() => View(await s.GetProjectionAsync());
 async Task LoadMemberships() => ViewBag.Memberships = (await s.GetMembershipTypesAsync()).Select(m => new SelectListItem(m.Name, m.Id.ToString())).ToList();
 public async Task<IActionResult> Create() { await LoadMemberships(); return View(); }
 [HttpPost, ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(Customer c) {
  if (!ModelState.IsValid) {
   await LoadMemberships();
   ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
   return View(c);
  }
  await s.AddAsync(c); return RedirectToAction(nameof(Index));
 }
}
