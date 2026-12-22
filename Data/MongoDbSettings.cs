namespace MovieRental.Data
{
    // Section "MongoDb" de appsettings.json
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = "mongodb://127.0.0.1:27017";
        public string DatabaseName { get; set; } = "CinemaReviewsDb";
        public string ReviewsCollection { get; set; } = "reviews";
    }
}
