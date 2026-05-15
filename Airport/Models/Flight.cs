namespace Airport.Models
{
    public class Flight
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; }
        public string FromAirport { get; set; }
        public string ToAirport { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public int PlaneId { get; set; }
        public string? Status { get; set; }

        public Plane? Plane { get; set; }
        public List<Ticket> Tickets { get; set; } = new();
    }
}
