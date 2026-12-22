using MovieRental.Models;

namespace MovieRental.ViewModels
{
    // TP1 Q5 : un film + la liste des clients qui l'ont réservé, sur une même vue
    public class MovieCustomerViewModel
    {
        public Movie Movie { get; set; } = new Movie();
        public List<Customer> Customers { get; set; } = new List<Customer>();
    }
}
