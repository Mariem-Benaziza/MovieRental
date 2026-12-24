using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieRental.Models;
namespace MovieRental.Areas.Identity.Pages.Account;
[AllowAnonymous]
public class LogoutModel(SignInManager<ApplicationUser> signIn) : PageModel {
 public async Task<IActionResult> OnPostAsync(string? returnUrl = null) {
  await signIn.SignOutAsync();
  return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToPage();
 }
}
