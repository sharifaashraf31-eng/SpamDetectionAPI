using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SpamDetectionAPI.Database;
using SpamDetectionAPI.Models;

namespace SpamDetectionAPI.Services
{
    public class RegistrationService
    {
        private readonly IMongoCollection<UserRegistration> _registrations;

        public RegistrationService(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);

            _registrations = database.GetCollection<UserRegistration>("Registrations");
        }

        public async Task CreateAsync(UserRegistration registration)
        {
            await _registrations.InsertOneAsync(registration);
        }

        public async Task<List<UserRegistration>> GetAllAsync()
        {
            return await _registrations.Find(_ => true).ToListAsync();
        }

        public async Task<long> CountByIpAsync(string ipAddress)
        {
            return await _registrations.CountDocumentsAsync(x => x.IpAddress == ipAddress);
        }

        public async Task<long> CountRecentRegistrationsByIpAsync(string ipAddress, int minutes)
        {
            var since = DateTime.UtcNow.AddMinutes(-minutes);

            return await _registrations.CountDocumentsAsync(x =>
                x.IpAddress == ipAddress &&
                x.CreatedAt >= since);
        }

        public async Task<long> CountSimilarEmailPrefixAsync(string email)
        {
            var prefix = email.Split('@')[0];
            prefix = System.Text.RegularExpressions.Regex.Replace(prefix, @"\d+$", "");

            var users = await _registrations.Find(_ => true).ToListAsync();

            return users.Count(x =>
            {
                var existingPrefix = x.Email.Split('@')[0];
                existingPrefix = System.Text.RegularExpressions.Regex.Replace(existingPrefix, @"\d+$", "");

                return existingPrefix.Equals(prefix, StringComparison.OrdinalIgnoreCase);
            });
        }

        public async Task<long> CountSimilarNamesAsync(string name)
        {
            var normalized = name.ToLower();
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"\d+", "");
            normalized = normalized.Replace(" ", "");

            var users = await _registrations.Find(_ => true).ToListAsync();

            return users.Count(x =>
            {
                var existing = x.Name.ToLower();
                existing = System.Text.RegularExpressions.Regex.Replace(existing, @"\d+", "");
                existing = existing.Replace(" ", "");

                return existing == normalized;
            });
        }
    }
}






