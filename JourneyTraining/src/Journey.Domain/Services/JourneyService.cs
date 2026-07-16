using Journey.Domain.Entities;
using Journey.Domain.Interfaces.Services;

namespace Journey.Domain.Services
{
    public class JourneyService : IJourneyService
    {

        public IReadOnlyList<JourneyEntity> Search(IEnumerable<JourneyEntity> journeys, string origin, string destination)
        {
            ArgumentNullException.ThrowIfNull(journeys);
            ArgumentException.ThrowIfNullOrWhiteSpace(origin);
            ArgumentException.ThrowIfNullOrWhiteSpace(destination);

            return journeys.Where(journey => 
                journey.Origin.Equals(origin, StringComparison.OrdinalIgnoreCase) &&
                journey.Destination.Equals(destination, StringComparison.OrdinalIgnoreCase))
                .OrderBy(journey => journey.Departure)
                .ToList();
        }
    }
}
