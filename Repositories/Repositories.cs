using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using MovieRental.Data;
using MovieRental.Models;
namespace MovieRental.Repositories;
public interface IGenericRepository<T> where T : class {
 IQueryable<T> Query(); Task<List<T>> GetAllAsync(); ValueTask<T?> GetByIdAsync(object id);
 Task<List<T>> FindAsync(Expression<Func<T,bool>> p);
 Task AddAsync(T e); void Update(T e); void Remove(T e); Task<int> SaveChangesAsync();
}
public class GenericRepository<T> : IGenericRepository<T> where T : class {
 protected readonly DbContext Db;
 public GenericRepository(CatalogDbContext c, RentalDbContext r) => Db = c.Model.FindEntityType(typeof(T)) != null ? c : r;
 public IQueryable<T> Query() => Db.Set<T>();
 public Task<List<T>> GetAllAsync() => Query().ToListAsync();
 public ValueTask<T?> GetByIdAsync(object id) => Db.Set<T>().FindAsync(id);
 public Task<List<T>> FindAsync(Expression<Func<T,bool>> p) => Query().Where(p).ToListAsync();
 public async Task AddAsync(T e) => await Db.AddAsync(e);
 public void Update(T e) => Db.Update(e);
 public void Remove(T e) => Db.Remove(e);
 public Task<int> SaveChangesAsync() => Db.SaveChangesAsync();
}
public interface IMovieRepository : IGenericRepository<Movie> { Task<List<Movie>> GetByGenreAsync(Guid id); Task<List<Movie>> GetAvailableAsync(); }
public class MovieRepository(CatalogDbContext c, RentalDbContext r) : GenericRepository<Movie>(c, r), IMovieRepository {
 public Task<List<Movie>> GetByGenreAsync(Guid id) => Query().Include(m => m.Genre).Where(m => m.GenreId == id).ToListAsync();
 public Task<List<Movie>> GetAvailableAsync() => Query().Include(m => m.Genre).Where(m => m.IsAvailable).ToListAsync();
}
