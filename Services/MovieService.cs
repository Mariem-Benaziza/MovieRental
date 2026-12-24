using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;
namespace MovieRental.Services;
public interface IMovieService {
 Task<(List<Movie>, int, int)> GetPageAsync(string? sort, int page, int size);
 Task<List<Movie>> GetAllAsync(); Task<Movie?> GetAsync(int id); Task SaveAsync(Movie m); Task DeleteAsync(int id);
 Task<List<Movie>> GetByGenreAsync(Guid g); Task<List<Movie>> GetOrderedAsync(); Task<List<Movie>> GetAvailableByGenreAsync(Guid g, int page, int size);
 Task<List<MovieListItemVm>> GetMovieListAsync(); Task<List<GenreCountVm>> GetMovieCountByGenreAsync();
 Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
 Task<List<Genre>> GetGenresAsync(); Task SaveGenreAsync(Genre g); Task<bool> CanDeleteGenreAsync(Guid id); Task<bool> DeleteGenreAsync(Guid id);
}
public class MovieService(IMovieRepository movies, IGenericRepository<Genre> genres, ILogger<MovieService> log) : IMovieService {
 IQueryable<Movie> Q => movies.Query().AsNoTracking().Include(m => m.Genre);
 public async Task<(List<Movie>, int, int)> GetPageAsync(string? sort, int page, int size) {
  var q = sort switch { "name_desc" => Q.OrderByDescending(m => m.Name), "genre" => Q.OrderBy(m => m.Genre!.Name), "genre_desc" => Q.OrderByDescending(m => m.Genre!.Name), _ => Q.OrderBy(m => m.Name) };
  size = Math.Max(1, size);
  var total = Math.Max(1, (int)Math.Ceiling(await q.CountAsync() / (double)size));
  page = Math.Clamp(page, 1, total);
  return (await q.Skip((page - 1) * size).Take(size).ToListAsync(), page, total);
 }
 public Task<List<Movie>> GetAllAsync() => Q.ToListAsync();
 public Task<Movie?> GetAsync(int id) => Q.FirstOrDefaultAsync(m => m.Id == id);
 public async Task SaveAsync(Movie m) {
  if (m.Id == 0) { m.IsAvailable = true; await movies.AddAsync(m); }
  else { var e = await movies.GetByIdAsync(m.Id) ?? throw new KeyNotFoundException(); e.Name = m.Name; e.GenreId = m.GenreId; e.IsAvailable = m.IsAvailable; }
  await movies.SaveChangesAsync();
 }
 public async Task DeleteAsync(int id) { var m = await movies.GetByIdAsync(id); if (m is { IsAvailable: true }) { movies.Remove(m); await movies.SaveChangesAsync(); } }
 public Task<List<Movie>> GetByGenreAsync(Guid g) => movies.GetByGenreAsync(g);
 public Task<List<Movie>> GetOrderedAsync() => Q.OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name).ToListAsync();
 public Task<List<Movie>> GetAvailableByGenreAsync(Guid g, int page, int size) {
  var q = Q.Where(m => m.IsAvailable && m.GenreId == g).OrderBy(m => m.Name).Skip((Math.Max(page,1) - 1) * size).Take(size);
  log.LogInformation("{Sql}", q.ToQueryString());
  // Comparaison ToList précoce : Q.ToList().Where(...).Skip(...).Take(...) filtre et pagine en mémoire
  return q.ToListAsync();
 }
 public Task<List<MovieListItemVm>> GetMovieListAsync() => movies.Query().Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable)).ToListAsync();
 public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync() {
  var counts = await movies.Query().GroupBy(m => m.GenreId).Select(x => new { x.Key, N = x.Count() }).ToDictionaryAsync(x => x.Key, x => x.N);
  return (await genres.GetAllAsync()).Select(g => new GenreCountVm(g.Name, counts.GetValueOrDefault(g.Id))).OrderByDescending(x => x.Count).ToList();
 }
 public Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable) {
  var q = Q;
  if (!string.IsNullOrWhiteSpace(keyword)) { var k = keyword.ToLower(); q = q.Where(m => m.Name.ToLower().Contains(k)); }
  if (genreId != null) q = q.Where(m => m.GenreId == genreId);
  if (onlyAvailable) q = q.Where(m => m.IsAvailable);
  return q.ToListAsync();
 }
 public Task<List<Genre>> GetGenresAsync() => genres.GetAllAsync();
 public async Task SaveGenreAsync(Genre g) { if (g.Id == Guid.Empty) await genres.AddAsync(g); else genres.Update(g); await genres.SaveChangesAsync(); }
 public async Task<bool> CanDeleteGenreAsync(Guid id) => !await movies.Query().AnyAsync(m => m.GenreId == id);
 public async Task<bool> DeleteGenreAsync(Guid id) {
  var g = await genres.GetByIdAsync(id); if (g == null || !await CanDeleteGenreAsync(id)) return false;
  genres.Remove(g); await genres.SaveChangesAsync(); return true;
 }
}
