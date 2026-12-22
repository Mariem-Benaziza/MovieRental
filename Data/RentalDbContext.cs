using MovieRental.Models;
using Microsoft.EntityFrameworkCore;

namespace MovieRental.Data
{
    // Contexte de LOCATION (MembershipType, Customer, Rental) -> base CinemaRentalDb, schéma "rental"
    public class RentalDbContext : DbContext
    {
        public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options) { }

        public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Rental> Rentals => Set<Rental>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.HasDefaultSchema("rental");

            // Customer -> MembershipType (N-1) : Restrict, on ne supprime pas
            // un type d'abonnement encore utilisé par des clients
            mb.Entity<Customer>()
                .HasOne(c => c.MembershipType)
                .WithMany()
                .HasForeignKey(c => c.MembershipTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Customer -> Rentals (1-N) : Cascade, les locations d'un client
            // supprimé n'ont plus de sens
            mb.Entity<Rental>()
                .HasOne(r => r.Customer)
                .WithMany(c => c.Rentals)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // TP3 : SEED du contexte de location (clés primaires explicites)
            mb.Entity<MembershipType>().HasData(
                new MembershipType { Id = 1, Name = "Standard", DiscountPercent = 0 },
                new MembershipType { Id = 2, Name = "Premium", DiscountPercent = 10 },
                new MembershipType { Id = 3, Name = "Gold", DiscountPercent = 20 });

            mb.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Amal Ben Salah", Email = "amal@example.com", MembershipTypeId = 2 },
                new Customer { Id = 2, Name = "Youssef Trabelsi", Email = "youssef@example.com", MembershipTypeId = 1 });
        }
    }
}
