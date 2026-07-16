using Journey.Domain.Entities;
using Journey.Domain.Services;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace Journey.Domain.UnitTests.Services
{
    [TestFixture]
    public class JourneyServiceTests
    {
        JourneyService service;
        private readonly JourneyEntity earliestJourney = new("New York", "Los Angeles", 299.99m, new DateTime(2026, 7, 20, 5, 0, 0));
        private readonly JourneyEntity secondJourney = new("New York", "Los Angeles", 300.50m, new DateTime(2026, 7, 20, 9, 0, 0));
        private readonly JourneyEntity latestJourney = new("New York", "Los Angeles", 299.99m, new DateTime(2026, 7, 20, 15, 0, 0));

        private List<JourneyEntity> allRoutes;

        [SetUp]
        public void AllTestsSetup()
        {
            allRoutes =
        [
                latestJourney,
                secondJourney,
                earliestJourney,
                new("Chicago", "Miami", 199.99m, new DateTime(2026, 7, 15 , 0, 0, 0)),
                new("San Francisco", "Seattle", 149.99m, new DateTime(2026, 7, 15 , 0, 0, 0))
            ];
            service = new JourneyService();
        }


        [Test]
        public void ShouldReturnTheCorrectNumberOfRoutes()
        {
            var result = service.Search(allRoutes, "New York", "Los Angeles");
            Assert.That(result.Count, Is.EqualTo(3));
        }

        [Test]
        public void ShouldReturnJourneysInTheCorrectOrder()
        {
            var result = service.Search(allRoutes, "New York", "Los Angeles");
            Assert.That(result.First(), Is.EqualTo(earliestJourney));
            Assert.That(result.Skip(1).First(), Is.EqualTo(secondJourney));
            Assert.That(result.Last(), Is.EqualTo(latestJourney));
        }

        [Test]
        public void ShouldReturnOnlyJourneysWithCorrectOrigin()
        {
            var result = service.Search(allRoutes, "New York", "Los Angeles");
            Assert.That(result.All(journey => journey.Origin == "New York"), Is.True);
        }

        [Test]
        public void ShouldReturnOnlyJourneysWithCorrectDestination()
        {
            var result = service.Search(allRoutes, "New York", "Los Angeles");
            Assert.That(result.All(journey => journey.Destination == "Los Angeles"), Is.True);
        }


        [Test]
        public void ShouldReturnEmptyListWhenNoOriginMatches()
        {
            var result = service.Search(allRoutes, "Belém", "Los Angeles");
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void ShouldReturnEmptyListWhenNoDestinationMatches()
        {
            var result = service.Search(allRoutes, "New York", "Belém");
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void ShouldFilterCaseInsensitive()
        {
            var result = service.Search(allRoutes, "NeW YOrk", "Los ANGEles");
            Assert.That(result.First(), Is.EqualTo(earliestJourney));
            Assert.That(result.Skip(1).First(), Is.EqualTo(secondJourney));
            Assert.That(result.Last(), Is.EqualTo(latestJourney));
        }

        [Test]
        public void ShouldThrowArgumentExceptionForEmptyOrigin()
        {
            Action action = () =>
service.Search(allRoutes, "", "Los Angeles");

            Assert.Throws<ArgumentException>(action);
        }

        [Test]
        public void ShouldThrowArgumentExceptionForEmptyDestination()
        {
            Action action = () =>
        service.Search(allRoutes, "New York", string.Empty);

            Assert.Throws<ArgumentException>(action);
        }

        [Test]
        public void ShouldThrowArgumentExceptionForNullJourneyList()
        {
            Action action = () =>
      service.Search(null, "New York", "Los Angeles");

            Assert.Throws<ArgumentNullException>(action);
        }
    }
}
