using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
namespace MovieRental.Data;
public class AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> o) : IdentityDbContext<ApplicationUser>(o);
