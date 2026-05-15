using Microsoft.EntityFrameworkCore;
using Airport.Models;

#nullable disable

namespace Airport.Infrastructure.Data
{
    public class AirportContext : DbContext
    {
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<Plane> Planes { get; set; }
        public DbSet<Luggage> Luggages { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<User> Users { get; set; }

        public AirportContext(DbContextOptions<AirportContext> options)
            : base(options)
        {
        }
    }
}
