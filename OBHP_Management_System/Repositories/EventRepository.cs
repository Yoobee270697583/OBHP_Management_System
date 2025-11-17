using Microsoft.Data.Sqlite;                           // SQLite DB provider
using OBHP_Management_System.Models;                  // Event model class
using OBHP_Management_System.Repositories.Interfaces; // IEventRepository interface
using System.Data;

namespace OBHP_Management_System.Repositories
{
    // Repository responsible for all Event-related database operations.
    // Inherits basic CRUD functionality from BaseRepository<Event>.
    public class EventRepository : BaseRepository<Event>, IEventRepository
    {
        // Pass connection string to base constructor
        public EventRepository(string connectionString) : base(connectionString) { }

        // Name of the Events table
        protected override string TableName => "Events";

        // SQL used when inserting a new event into the database
        protected override string InsertQuery => @"
            INSERT INTO Events (Title, Description, EventDate, Duration, MaxCapacity, CurrentBookings, Price, IsActive, Image) 
            VALUES (@Title, @Description, @EventDate, @Duration, @MaxCapacity, @CurrentBookings, @Price, @IsActive, @Image);
            SELECT last_insert_rowid();";

        // SQL used to update an existing event
        protected override string UpdateQuery => @"
            UPDATE Events 
            SET Title = @Title, Description = @Description, EventDate = @EventDate, 
                Duration = @Duration, MaxCapacity = @MaxCapacity, CurrentBookings = @CurrentBookings,
                Price = @Price, IsActive = @IsActive, Image = @Image 
            WHERE Id = @Id";

        // Maps a SQLite row into an Event model instance
        protected override Event MapFromReader(SqliteDataReader reader)
        {
            return new Event
            {
                Id = reader.GetInt32("Id"),
                Title = reader.GetString("Title"),
                // Check null fields safely
                Description = reader.IsDBNull("Description") ? string.Empty : reader.GetString("Description"),
                EventDate = DateTime.Parse(reader.GetString("EventDate")),
                Duration = TimeSpan.Parse(reader.GetString("Duration")),
                MaxCapacity = reader.GetInt32("MaxCapacity"),
                CurrentBookings = reader.GetInt32("CurrentBookings"),
                Price = reader.GetDecimal("Price"),
                // SQLite stores bools as 0/1
                IsActive = reader.GetInt32("IsActive") == 1,
                Image = reader.IsDBNull("Image") ? string.Empty : reader.GetString("Image")
            };
        }

        // Adds parameters to INSERT/UPDATE SQL commands
        protected override void AddParameters(SqliteCommand command, Event eventEntity)
        {
            command.Parameters.AddWithValue("@Id", eventEntity.Id);
            command.Parameters.AddWithValue("@Title", eventEntity.Title);
            command.Parameters.AddWithValue("@Description", eventEntity.Description ?? string.Empty);
            command.Parameters.AddWithValue("@EventDate", eventEntity.EventDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@Duration", eventEntity.Duration.ToString());
            command.Parameters.AddWithValue("@MaxCapacity", eventEntity.MaxCapacity);
            command.Parameters.AddWithValue("@CurrentBookings", eventEntity.CurrentBookings);
            command.Parameters.AddWithValue("@Price", eventEntity.Price);
            command.Parameters.AddWithValue("@IsActive", eventEntity.IsActive ? 1 : 0);
            command.Parameters.AddWithValue("@Image", eventEntity.Image ?? string.Empty);
        }

        // Returns all events that are currently active (IsActive = 1)
        public async Task<List<Event>> GetActiveEventsAsync()
        {
            var events = new List<Event>();
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM Events WHERE IsActive = 1";
            using var command = new SqliteCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                events.Add(MapFromReader(reader));
            }

            return events;
        }

        // Returns all upcoming events where:
        // - Event is active
        // - EventDate is in the future
        public async Task<List<Event>> GetUpcomingEventsAsync()
        {
            var events = new List<Event>();
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM Events WHERE IsActive = 1 AND EventDate > @now ORDER BY EventDate";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                events.Add(MapFromReader(reader));
            }

            return events;
        }

        // Updates the CurrentBookings count for a specific event
        public async Task<bool> UpdateBookingCountAsync(int eventId, int newCount)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "UPDATE Events SET CurrentBookings = @count WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);

            command.Parameters.AddWithValue("@count", newCount);
            command.Parameters.AddWithValue("@id", eventId);

            // Returns true if at least one row was updated
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
    }
}
