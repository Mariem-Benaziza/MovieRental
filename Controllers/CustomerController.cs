using MovieRental.Data;
using MovieRental.Models;
using MovieRental.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MovieRental.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class CustomerController : Controller
    {
        private readonly RentalDbContext _db;

        public CustomerController(RentalDbContext db) => _db = db;

        // ------------------------------------------------------------------
        // TP3 - Méthode 1 : Include (charge les entités Customer + MembershipType complètes)
        // ------------------------------------------------------------------
        public async Task<IActionResult> Index()
        {
            var query = _db.Customers
                .AsNoTracking()
                .Include(c => c.MembershipType)
                .OrderBy(c => c.Name);

            Console.WriteLine("===== SQL (Include) =====");
            Console.WriteLine(query.ToQueryString());

            var customers = await query.ToListAsync();
            return View(customers);
        }

        // ------------------------------------------------------------------
        // TP3 - Méthode 2 : Select vers un ViewModel (seulement les colonnes utiles)
        // ------------------------------------------------------------------
        public async Task<IActionResult> IndexProjection()
        {
            var query = _db.Customers
                .OrderBy(c => c.Name)
                .Select(c => new CustomerListItemViewModel
                {
                    Name = c.Name,
                    Email = c.Email,
                    MembershipName = c.MembershipType!.Name,
                    DiscountPercent = c.MembershipType.DiscountPercent
                });

            Console.WriteLine("===== SQL (Select / projection) =====");
            Console.WriteLine(query.ToQueryString());

            var customers = await query.ToListAsync();
            return View(customers);
        }

        // ------------------------------------------------------------------
        // TP3 : ajout d'un client
        // ------------------------------------------------------------------
        public IActionResult Create()
        {
            LoadMemberships();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Memberships = _db.MembershipTypes.AsNoTracking().Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() }).ToList();

                // Liste de toutes les erreurs de liaison et de validation
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return View(c);
            }
            _db.Customers.Add(c);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private void LoadMemberships()
        {
            ViewBag.Memberships = _db.MembershipTypes
                .AsNoTracking()
                .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
                .ToList();
        }
    }
}
