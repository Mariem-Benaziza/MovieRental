using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;
namespace MovieRental.Services;
public interface IRentalService {
 Task<int> EnsureCustomerAsync(ApplicationUser u); Task<string?> RentAsync(string userId, int movieId);
 Task<List<RentalVm>> GetRentalHistoryAsync(int customerId); Task<List<RentalVm>> GetLastRentalsAsync(int customerId, int n);
 Task<RentalVm?> GetDetailsAsync(int rentalId, int customerId);
 Task<List<TopMovieVm>> GetMostRentedMoviesAsync(int top); Task<List<Movie>> GetNeverRentedMoviesAsync(); Task<double> GetAverageRentalsPerCustomerAsync();
}
public class RentalService(IGenericRepository<Rental> rentals, IGenericRepository<Customer> customers, IMovieRepository movies, UserManager<ApplicationUser> users) : IRentalService {
 public async Task<int> EnsureCustomerAsync(ApplicationUser u) {
  if (u.CustomerId is int id) return id;
  var c = await customers.Query().FirstOrDefaultAsync(x => x.Email == u.Email);
  if (c == null) { c = new Customer { Name = u.Email!, Email = u.Email, MembershipTypeId = 1 }; await customers.AddAsync(c); await customers.SaveChangesAsync(); }
  u.CustomerId = c.Id; await users.UpdateAsync(u); return c.Id;
 }
 public async Task<string?> RentAsync(string userId, int movieId) {
  var u = await users.FindByIdAsync(userId); if (u == null) return "Utilisateur introuvable";
  var cid = await EnsureCustomerAsync(u);
  var m = await movies.GetByIdAsync(movieId);
  if (m is not { IsAvailable: true }) return "Film introuvable ou indisponible";
  m.IsAvailable = false;
  try { await movies.SaveChangesAsync(); }
  catch (DbUpdateConcurrencyException) { return "Ce film vient d'être loué"; }
  try { await rentals.AddAsync(new Rental { MovieId = movieId, CustomerId = cid, RentedAt = DateTime.UtcNow }); await rentals.SaveChangesAsync(); }
  catch { m.IsAvailable = true; await movies.SaveChangesAsync(); throw; } // compensation
  return null;
 }
 // 2 requêtes au total : pas de N+1
 async Task<List<RentalVm>> Map(IQueryable<Rental> q) {
  var list = await q.AsNoTracking().ToListAsync();
  var ids = list.Select(r => r.MovieId).Distinct().ToList();
  var titles = await movies.Query().Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => m.Name);
  return list.Select(r => new RentalVm(r.Id, titles.GetValueOrDefault(r.MovieId, "(supprimé)"), r.RentedAt)).ToList();
 }
 IQueryable<Rental> Of(int c) => rentals.Query().Where(r => r.CustomerId == c).OrderByDescending(r => r.RentedAt);
 public Task<List<RentalVm>> GetRentalHistoryAsync(int c) => Map(Of(c));
 public Task<List<RentalVm>> GetLastRentalsAsync(int c, int n) => Map(Of(c).Take(n));
 public async Task<RentalVm?> GetDetailsAsync(int id, int c) => (await Map(rentals.Query().Where(r => r.Id == id && r.CustomerId == c))).FirstOrDefault();
 public async Task<List<TopMovieVm>> GetMostRentedMoviesAsync(int top) {
  var stats = await rentals.Query().GroupBy(r => r.MovieId).Select(g => new { g.Key, N = g.Count() }).OrderByDescending(x => x.N).Take(top).ToListAsync();
  var ids = stats.Select(s => s.Key).ToList();
  var t = await movies.Query().Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => m.Name);
  return stats.Select(s => new TopMovieVm(t.GetValueOrDefault(s.Key, "?"), s.N)).ToList();
 }
 public async Task<List<Movie>> GetNeverRentedMoviesAsync() {
  var ids = await rentals.Query().Select(r => r.MovieId).Distinct().ToListAsync();
  return await movies.Query().Where(m => !ids.Contains(m.Id)).ToListAsync();
 }
 public async Task<double> GetAverageRentalsPerCustomerAsync() => await customers.Query().Select(c => (double?)c.Rentals.Count()).AverageAsync() ?? 0;
}
