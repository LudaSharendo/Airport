namespace Airport.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int FlightId { get; set; }
        public int PassengerId { get; set; }
        public string SeatNumber { get; set; }
        public string Status { get; set; }
        public DateTime PurchaseDate { get; set; }
        
        public Flight Flight { get; set; }
        public Passenger Passenger { get; set; }
        public List<Luggage> Luggages { get; set; } = new();
    }
}
