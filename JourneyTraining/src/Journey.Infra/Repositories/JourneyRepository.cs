using Journey.Domain.Entities;
using Journey.Domain.Interfaces.Repositories;

namespace Journey.Infra.Repositories
{
    public class JourneyRepository : IJourneyRepository
    {
        public Task<IEnumerable<JourneyEntity>> GetAllJourneyAsync()
        {
            return Task.FromResult<IEnumerable<JourneyEntity>>(new List<JourneyEntity>
            {
                new JourneyEntity("New York", "Los Angeles", 299.99m, new DateTime(2026, 7, 20 , 15, 0, 0)),
                new JourneyEntity("New York", "Los Angeles", 300.50m, new DateTime(2026, 7, 20 , 9, 0, 0)),
                new JourneyEntity("New York", "Los Angeles", 299.99m, new DateTime(2026, 7, 20 , 5, 0, 0)),
                new JourneyEntity("Chicago", "Miami", 199.99m, new DateTime(2026, 7, 15 , 0, 0, 0)),
                new JourneyEntity("San Francisco", "Seattle", 149.99m, new DateTime(2026, 7, 15 , 0, 0, 0))
            });
        }
    }
}
