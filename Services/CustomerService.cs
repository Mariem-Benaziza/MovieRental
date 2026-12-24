using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;
namespace MovieRental.Services;
public interface ICustomerService {
 Task<List<Customer>> GetWithIncludeAsync(); Task<List<CustomerListItemViewModel>> GetProjectionAsync();
 Task<List<MembershipType>> GetMembershipTypesAsync(); Task AddAsync(Customer c);
}
public class CustomerService(IGenericRepository<Customer> customers, IGenericRepository<MembershipType> types) : ICustomerService {
 // TP3 : Include (entités complètes)
 public Task<List<Customer>> GetWithIncludeAsync() {
  var q = customers.Query().AsNoTracking().Include(c => c.MembershipType).OrderBy(c => c.Name);
  Console.WriteLine("===== SQL (Include) =====\n" + q.ToQueryString());
  return q.ToListAsync();
 }
 // TP3 : Select (colonnes utiles seulement)
 public Task<List<CustomerListItemViewModel>> GetProjectionAsync() {
  var q = customers.Query().OrderBy(c => c.Name).Select(c => new CustomerListItemViewModel {
   Name = c.Name, Email = c.Email, MembershipName = c.MembershipType!.Name, DiscountPercent = c.MembershipType.DiscountPercent });
  Console.WriteLine("===== SQL (Select) =====\n" + q.ToQueryString());
  return q.ToListAsync();
 }
 public Task<List<MembershipType>> GetMembershipTypesAsync() => types.GetAllAsync();
 public async Task AddAsync(Customer c) { await customers.AddAsync(c); await customers.SaveChangesAsync(); }
}
