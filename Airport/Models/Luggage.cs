namespace Airport.Models
{
    public class Luggage
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public decimal Weight { get; set; }
        public string Status { get; set; }
        
        public Ticket Ticket { get; set; }
    }
}
