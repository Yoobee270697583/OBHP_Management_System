using Microsoft.Data.Sqlite;
using OBHP_Management_System.Models;
using OBHP_Management_System.Repositories.Interfaces;

namespace OBHP_Management_System.Repositories
{
    public class BookingRepository : BaseRepository<Booking>, IBookingRepository
    {
        public BookingRepository(string connectionString) : base(connectionString) { }

        protected override string TableName => "Bookings";

        protected override string InsertQuery => @"
            INSERT INTO Bookings (VisitorId, EventId, BookingDate, NumberOfTickets, TotalPrice, Status) 
            VALUES (@VisitorId, @EventId, @BookingDate, @NumberOfTickets, @TotalPrice, @Status);
            SELECT last_insert_rowid();";

        protected override string UpdateQuery => @"
            UPDATE Bookings 
            SET VisitorId = @VisitorId, EventId = @EventId, BookingDate = @BookingDate, 
                NumberOfTickets = @NumberOfTickets, TotalPrice = @TotalPrice, Status = @Status 
            WHERE Id = @Id";

        protected override Booking MapFromReader(SqliteDataReader reader)
        {
            return new Booking
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                VisitorId = reader.GetInt32(reader.GetOrdinal("VisitorId")),
                EventId = reader.GetInt32(reader.GetOrdinal("EventId")),
                BookingDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("BookingDate"))),
                NumberOfTickets = reader.GetInt32(reader.GetOrdinal("NumberOfTickets")),
                TotalPrice = reader.GetDecimal(reader.GetOrdinal("TotalPrice")),
                Status = reader.GetString(reader.GetOrdinal("Status"))
            };
        }

        protected override void AddParameters(SqliteCommand command, Booking booking)
        {
            command.Parameters.AddWithValue("@Id", booking.Id);
            command.Parameters.AddWithValue("@VisitorId", booking.VisitorId);
            command.Parameters.AddWithValue("@EventId", booking.EventId);
            command.Parameters.AddWithValue("@BookingDate", booking.BookingDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@NumberOfTickets", booking.NumberOfTickets);
            command.Parameters.AddWithValue("@TotalPrice", booking.TotalPrice);
            command.Parameters.AddWithValue("@Status", booking.Status);
        }

        public async Task<List<Booking>> GetBookingsByVisitorIdAsync(int visitorId)
        {
            var bookings = new List<Booking>();
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // Join with Events to get event details
            var query = @"
                SELECT b.Id, b.VisitorId, b.EventId, b.BookingDate, b.NumberOfTickets, b.TotalPrice, b.Status,
                       e.Title, e.EventDate, e.Duration 
                FROM Bookings b 
                INNER JOIN Events e ON b.EventId = e.Id 
                WHERE b.VisitorId = @visitorId 
                ORDER BY e.EventDate DESC";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@visitorId", visitorId);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var booking = MapFromReader(reader);

                // Populate navigation property
                booking.Event = new Event
                {
                    Id = booking.EventId,
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    EventDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EventDate"))),
                    Duration = TimeSpan.Parse(reader.GetString(reader.GetOrdinal("Duration")))
                };

                bookings.Add(booking);
            }
            return bookings;
        }

        public async Task<List<Booking>> GetBookingsByEventIdAsync(int eventId)
        {
            var bookings = new List<Booking>();
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM Bookings WHERE EventId = @eventId";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@eventId", eventId);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                bookings.Add(MapFromReader(reader));
            }
            return bookings;
        }

        public async Task<Booking?> GetBookingWithDetailsAsync(int bookingId)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"
                SELECT b.Id, b.VisitorId, b.EventId, b.BookingDate, b.NumberOfTickets, b.TotalPrice, b.Status,
                       e.Title, e.EventDate, e.Duration, e.Image 
                FROM Bookings b 
                INNER JOIN Events e ON b.EventId = e.Id 
                WHERE b.Id = @bookingId";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@bookingId", bookingId);
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var booking = MapFromReader(reader);
                booking.Event = new Event
                {
                    Id = booking.EventId,
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    EventDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EventDate"))),
                    Duration = TimeSpan.Parse(reader.GetString(reader.GetOrdinal("Duration"))),
                    Image = reader.IsDBNull(reader.GetOrdinal("Image")) ? string.Empty : reader.GetString(reader.GetOrdinal("Image"))
                };
                return booking;
            }
            return null;
        }
    }
}