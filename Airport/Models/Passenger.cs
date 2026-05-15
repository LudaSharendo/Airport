namespace Airport.Models
{
    public class Passenger
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PassportNumber { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        
        public List<Ticket> Tickets { get; set; } = new();
    }
}
