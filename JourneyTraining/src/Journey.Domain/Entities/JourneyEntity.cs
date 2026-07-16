namespace Journey.Domain.Entities
{
    public record JourneyEntity
    {
        public JourneyEntity() { }
        public JourneyEntity(string origin, string destination, decimal price, DateTime departure)
        {
            Origin = origin;
            Destination = destination;
            Price = price;
            Departure = departure;
        }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public decimal Price { get; set; }
        public DateTime Departure { get; set; }
    }
}
