using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SpamDetectionAPI.Models
{
    public class SystemLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string IpAddress { get; set; } = string.Empty;

        public int SpamScore { get; set; }

        public string Classification { get; set; } = string.Empty;

        public string Decision { get; set; } = string.Empty;

        public string Endpoint { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string LogType { get; set; } = "INFO";
    }
}