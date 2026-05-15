namespace Airport.Models
{
    public class Plane
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public string TailNumber { get; set; }
        public int Capacity { get; set; }
        
        public List<Flight> Flights { get; set; } = new();
    }
}
