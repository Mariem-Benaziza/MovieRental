using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieRental.Models;
namespace MovieRental.Areas.Identity.Pages.Account;
[AllowAnonymous]
public class LoginModel(SignInManager<ApplicationUser> signIn) : PageModel {
 [BindProperty] public InputModel Input { get; set; } = new();
 [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }
 public class InputModel {
  [Required, EmailAddress, Display(Name = "E-mail")] public string Email { get; set; } = "";
  [Required, DataType(DataType.Password), Display(Name = "Mot de passe")] public string Password { get; set; } = "";
  public bool RememberMe { get; set; }
 }
 public async Task<IActionResult> OnPostAsync() {
  if (!ModelState.IsValid) return Page();
  var r = await signIn.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);
  if (r.Succeeded) return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : "/");
  ModelState.AddModelError("", r.IsLockedOut ? "Compte temporairement bloqué." : "E-mail ou mot de passe incorrect.");
  return Page();
 }
}
