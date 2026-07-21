using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SpamDetectionAPI.Models
{
    public class UserRegistration
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Company { get; set; } = string.Empty;

        public string IpAddress { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? UserAgent { get; set; }
        public int SpamScore { get; set; }

        public string Classification { get; set; } = string.Empty;

        public string Recommendation { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public List<string> Reasons { get; set; } = new List<string>();
        public int AiConfidence { get; set; }
        public int ConfidenceScore { get; set; }
    }
}