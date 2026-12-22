namespace MovieRental.ViewModels;
public record MovieListItemVm(string Name, string GenreName, bool IsAvailable);
public record GenreCountVm(string GenreName, int Count);
public record RentalVm(int Id, string Title, DateTime RentedAt);
public record TopMovieVm(string Title, int Count);
public record UserVm(string? Email, string City);
