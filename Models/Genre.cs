namespace MovieRental.Models
{
    public class Genre
    {
        public Guid Id { get; set; }              // TP3 : identifiant Guid (seed depuis genres.json)
        public string Name { get; set; } = string.Empty;
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
