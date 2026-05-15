using Airport.Models;

namespace Airport.Infrastructure.Data
{
    public static class SeedData
    {
        public static void SeedDatabase(AirportContext context)
        {
            context.Luggages.RemoveRange(context.Luggages);
            context.Tickets.RemoveRange(context.Tickets);
            context.Flights.RemoveRange(context.Flights);
            context.Passengers.RemoveRange(context.Passengers);
            context.Planes.RemoveRange(context.Planes);
            context.Users.RemoveRange(context.Users);
            context.SaveChanges();

            
            var plane1 = new Plane { Model = "Boeing 737-800", TailNumber = "RA-73651", Capacity = 189 };
            var plane2 = new Plane { Model = "Airbus A320", TailNumber = "RA-89012", Capacity = 180 };
            var plane3 = new Plane { Model = "Boeing 777-300", TailNumber = "RA-77301", Capacity = 396 };
            
            context.Planes.AddRange(plane1, plane2, plane3);
            context.SaveChanges();

            
            var passenger1 = new Passenger { FullName = "Иванов Иван Иванович", PassportNumber = "1234567890", Email = "ivanov@mail.ru", Phone = "+375251234567" };
            var passenger2 = new Passenger { FullName = "Петрова Мария Сергеевна", PassportNumber = "0987654321", Email = "petrova@mail.ru", Phone = "+375297654321" };
            var passenger3 = new Passenger { FullName = "Сидоров Алексей Петрович", PassportNumber = "1122334455", Email = "sidorov@mail.ru", Phone = "+375295554433" };
            
            context.Passengers.AddRange(passenger1, passenger2, passenger3);
            context.SaveChanges();

           
            context.Flights.AddRange(
                new Flight
                {
                    FlightNumber = "SU100",
                    FromAirport = "SVO",
                    ToAirport = "JFK",
                    DepartureTime = new DateTime(2025, 8, 1, 10, 0, 0, DateTimeKind.Utc),
                    ArrivalTime = new DateTime(2025, 8, 1, 20, 0, 0, DateTimeKind.Utc),
                    PlaneId = plane1.Id,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SU200",
                    FromAirport = "SVO",
                    ToAirport = "DXB",
                    DepartureTime = new DateTime(2025, 8, 5, 14, 0, 0, DateTimeKind.Utc),
                    ArrivalTime = new DateTime(2025, 8, 5, 20, 0, 0, DateTimeKind.Utc),
                    PlaneId = plane2.Id,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SU300",
                    FromAirport = "LED",
                    ToAirport = "AYT",
                    DepartureTime = new DateTime(2025, 9, 1, 8, 0, 0, DateTimeKind.Utc),
                    ArrivalTime = new DateTime(2025, 9, 1, 12, 0, 0, DateTimeKind.Utc),
                    PlaneId = plane3.Id,
                    Status = "Scheduled"
                }
            );
            context.SaveChanges();

            
            var flight1 = context.Flights.First(f => f.FlightNumber == "SU100");
            var flight2 = context.Flights.First(f => f.FlightNumber == "SU200");
            
            context.Tickets.AddRange(
                new Ticket
                {
                    FlightId = flight1.Id,
                    PassengerId = passenger1.Id,
                    SeatNumber = "12A",
                    Status = "Confirmed",
                    PurchaseDate = DateTime.UtcNow
                },
                new Ticket
                {
                    FlightId = flight1.Id,
                    PassengerId = passenger2.Id,
                    SeatNumber = "12B",
                    Status = "Confirmed",
                    PurchaseDate = DateTime.UtcNow
                },
                new Ticket
                {
                    FlightId = flight2.Id,
                    PassengerId = passenger3.Id,
                    SeatNumber = "5C",
                    Status = "Confirmed",
                    PurchaseDate = DateTime.UtcNow
                }
            );
            context.SaveChanges();

            
            var ticket1 = context.Tickets.First(t => t.SeatNumber == "12A");
            var ticket2 = context.Tickets.First(t => t.SeatNumber == "12B");
            var ticket3 = context.Tickets.First(t => t.SeatNumber == "5C");
            
            context.Luggages.AddRange(
                new Luggage { TicketId = ticket1.Id, Weight = 23.5m, Status = "Checked" },
                new Luggage { TicketId = ticket2.Id, Weight = 18.0m, Status = "Checked" },
                new Luggage { TicketId = ticket3.Id, Weight = 30.0m, Status = "Checked" }
            );
            context.SaveChanges();

            context.Users.AddRange(
                new User { FullName = "Администратор", Login = "admin", Email = "admin@airport.com", Role = "Admin", IsActive = true },
                new User { FullName = "Иванов Иван Иванович", Login = "ivanov", Email = "ivanov@mail.ru", Role = "Client", IsActive = true },
                new User { FullName = "Петрова Мария Сергеевна", Login = "petrova", Email = "petrova@mail.ru", Role = "Client", IsActive = true }
            );
            context.SaveChanges();
        }
    }
}
