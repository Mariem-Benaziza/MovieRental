using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MovieRental.Models
{
    // Document MongoDB (collection "reviews") : structure variable, pas de schéma imposé
    [BsonIgnoreExtraElements]
    public class Review
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public int MovieId { get; set; }          // référence logique vers Movie (SQL Server)

        public string CustomerName { get; set; } = string.Empty;

        public int Rating { get; set; }           // note de 1 à 5

        public string? Comment { get; set; }

        [BsonIgnoreIfNull]
        public List<string>? Tags { get; set; }   // étiquettes (facultatif)

        [BsonIgnoreIfNull]
        public bool? Spoiler { get; set; }        // mention « spoiler » (facultatif)

        [BsonIgnoreIfNull]
        public string? Language { get; set; }     // langue (facultatif)

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
