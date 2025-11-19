using Microsoft.Data.Sqlite;                           // SQLite provider
using OBHP_Management_System.Models;                  // Booking and Event models
using OBHP_Management_System.Repositories.Interfaces; // IBookingRepository interface

namespace OBHP_Management_System.Repositories
{
    // Repository for managing Booking records in the database.
    // Inherits common CRUD logic from BaseRepository<Booking>
    // and adds extra methods for retrieving bookings with related data.
    public class BookingRepository : BaseRepository<Booking>, IBookingRepository
    {
        // Constructor passes the connection string to the BaseRepository
        public BookingRepository(string connectionString) : base(connectionString) { }

        // Name of the table this repository works with
        protected override string TableName => "Bookings";

        // SQL used to insert a new Booking and return its newly created Id
        protected override string InsertQuery => @"
            INSERT INTO Bookings (VisitorId, EventId, BookingDate, NumberOfTickets, TotalPrice, Status) 
            VALUES (@VisitorId, @EventId, @BookingDate, @NumberOfTickets, @TotalPrice, @Status);
            SELECT last_insert_rowid();";

        // SQL used to update an existing Booking
        protected override string UpdateQuery => @"
            UPDATE Bookings 
            SET VisitorId = @VisitorId, EventId = @EventId, BookingDate = @BookingDate, 
                NumberOfTickets = @NumberOfTickets, TotalPrice = @TotalPrice, Status = @Status 
            WHERE Id = @Id";

        // Maps a database row into a Booking object
        protected override Booking MapFromReader(SqliteDataReader reader)
        {
            return new Booking
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                VisitorId = reader.GetInt32(reader.GetOrdinal("VisitorId")),
                EventId = reader.GetInt32(reader.GetOrdinal("EventId")),
                // BookingDate is stored as text, so we parse it
                BookingDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("BookingDate"))),
                NumberOfTickets = reader.GetInt32(reader.GetOrdinal("NumberOfTickets")),
                TotalPrice = reader.GetDecimal(reader.GetOrdinal("TotalPrice")),
                Status = reader.GetString(reader.GetOrdinal("Status"))
            };
        }

        // Adds parameters for INSERT/UPDATE commands from the Booking object
        protected override void AddParameters(SqliteCommand command, Booking booking)
        {
            command.Parameters.AddWithValue("@Id", booking.Id);
            command.Parameters.AddWithValue("@VisitorId", booking.VisitorId);
            command.Parameters.AddWithValue("@EventId", booking.EventId);
            // Store date as a formatted string
            command.Parameters.AddWithValue("@BookingDate", booking.BookingDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@NumberOfTickets", booking.NumberOfTickets);
            command.Parameters.AddWithValue("@TotalPrice", booking.TotalPrice);
            command.Parameters.AddWithValue("@Status", booking.Status);
        }

        // ✅ OVERRIDE DeleteAsync to perform hard delete (Bookings don't have IsActive)
        public override async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM Bookings WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        // ✅ OVERRIDE GetAllAsync to remove IsActive filter
        public override async Task<List<Booking>> GetAllAsync()
        {
            var bookings = new List<Booking>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"
                SELECT 
                    b.Id, b.VisitorId, b.EventId, b.BookingDate, b.NumberOfTickets, b.TotalPrice, b.Status,
                    v.FirstName, v.LastName, v.Email,
                    e.Title, e.EventDate, e.Duration
                FROM Bookings b
                INNER JOIN Visitors v ON b.VisitorId = v.Id
                INNER JOIN Events e ON b.EventId = e.Id
                ORDER BY b.BookingDate DESC";

            using var command = new SqliteCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var booking = MapFromReader(reader);

                // Populate Visitor navigation property
                booking.Visitor = new Visitor
                {
                    Id = booking.VisitorId,
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                };

                // Populate Event navigation property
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

        public async Task<List<Booking>> GetBookingsByVisitorIdAsync(int visitorId)
        {
            var bookings = new List<Booking>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"
                SELECT 
                    b.Id, b.VisitorId, b.EventId, b.BookingDate, b.NumberOfTickets, b.TotalPrice, b.Status,
                    v.FirstName, v.LastName, v.Email,
                    e.Title, e.EventDate, e.Duration
                FROM Bookings b
                INNER JOIN Visitors v ON b.VisitorId = v.Id
                INNER JOIN Events e ON b.EventId = e.Id
                WHERE b.VisitorId = @visitorId
                ORDER BY e.EventDate DESC";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@visitorId", visitorId);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var booking = MapFromReader(reader);

                booking.Visitor = new Visitor
                {
                    Id = booking.VisitorId,
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                };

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

            var query = @"
                SELECT 
                    b.Id, b.VisitorId, b.EventId, b.BookingDate, b.NumberOfTickets, b.TotalPrice, b.Status,
                    v.FirstName, v.LastName, v.Email
                FROM Bookings b
                INNER JOIN Visitors v ON b.VisitorId = v.Id
                WHERE b.EventId = @eventId";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@eventId", eventId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var booking = MapFromReader(reader);

                booking.Visitor = new Visitor
                {
                    Id = booking.VisitorId,
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                };

                bookings.Add(booking);
            }

            return bookings;
        }

        public async Task<Booking?> GetBookingWithDetailsAsync(int bookingId)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"
                SELECT 
                    b.Id, b.VisitorId, b.EventId, b.BookingDate, b.NumberOfTickets, b.TotalPrice, b.Status,
                    v.FirstName, v.LastName, v.Email,
                    e.Title, e.EventDate, e.Duration, e.Image
                FROM Bookings b
                INNER JOIN Visitors v ON b.VisitorId = v.Id
                INNER JOIN Events e ON b.EventId = e.Id
                WHERE b.Id = @bookingId";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@bookingId", bookingId);
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var booking = MapFromReader(reader);

                booking.Visitor = new Visitor
                {
                    Id = booking.VisitorId,
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                };

                booking.Event = new Event
                {
                    Id = booking.EventId,
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    EventDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("EventDate"))),
                    Duration = TimeSpan.Parse(reader.GetString(reader.GetOrdinal("Duration"))),
                    Image = reader.IsDBNull(reader.GetOrdinal("Image"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("Image"))
                };

                return booking;
            }

            return null;
        }
        // Checks if a visitor already has an active booking for event
        public async Task<bool> HasActiveBookingAsync(int visitorId, int eventId)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"
        SELECT COUNT(*) 
        FROM Bookings 
        WHERE VisitorId = @visitorId 
        AND EventId = @eventId 
        AND Status != 'Cancelled'";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@visitorId", visitorId);
            command.Parameters.AddWithValue("@eventId", eventId);

            var count = Convert.ToInt32(await command.ExecuteScalarAsync());
            return count > 0;
        }
    }
}