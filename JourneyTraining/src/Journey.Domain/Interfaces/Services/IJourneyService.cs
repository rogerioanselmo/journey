using Journey.Domain.Entities;

namespace Journey.Domain.Interfaces.Services
{
    public interface IJourneyService
    {
        IReadOnlyList<JourneyEntity> Search(IEnumerable<JourneyEntity> journeys, string origin, string destination);
    }
}
