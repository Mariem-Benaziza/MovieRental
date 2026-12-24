using Microsoft.AspNetCore.Identity;
namespace MovieRental.Models;
public class ApplicationUser : IdentityUser { public string City { get; set; } = ""; public int? CustomerId { get; set; } }
