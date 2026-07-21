using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SpamDetectionAPI.Database;
using SpamDetectionAPI.Models;

namespace SpamDetectionAPI.Services
{
    public class LoggingService
    {
        private readonly IMongoDatabase? _database;

        public LoggingService(IMongoClient client, IOptions<MongoDbSettings> settings)
        {
            try
            {
                _database = client.GetDatabase(settings.Value.DatabaseName);
            }
            catch
            {
                // prevent app crash
                _database = null;
            }
        }

        public async Task CreateLogAsync(SystemLog log)
        {
            if (_database == null)
                return; // fail silently instead of crashing

            var collection = _database.GetCollection<SystemLog>("logs");
            await collection.InsertOneAsync(log);
        }
        public async Task<List<SystemLog>> GetAllLogsAsync()
        {
            return new List<SystemLog>();
        }
    }
}