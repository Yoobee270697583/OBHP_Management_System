using Microsoft.Data.Sqlite;                           // SQLite database provider
using OBHP_Management_System.Models;                  // Attraction model class
using OBHP_Management_System.Repositories.Interfaces; // IAttractionRepository interface
using System.Data;

namespace OBHP_Management_System.Repositories
{
    // Repository for managing Attraction records in the database.
    // Inherits base CRUD functionality from BaseRepository<Attraction>
    // and provides overrides where the Attractions table behaves differently.
    public class AttractionRepository : BaseRepository<Attraction>, IAttractionRepository
    {
        // Constructor passes connection string up to the base repository
        public AttractionRepository(string connectionString) : base(connectionString) { }

        // Name of the database table this repository works with
        protected override string TableName => "Attractions";

        // SQL query for inserting a new Attraction
        // Returns the created record's Id using last_insert_rowid()
        protected override string InsertQuery => @"
            INSERT INTO Attractions (Name, Description) 
            VALUES (@Name, @Description);
            SELECT last_insert_rowid();";

        // SQL query for updating an existing Attraction
        protected override string UpdateQuery => @"
            UPDATE Attractions 
            SET Name = @Name, Description = @Description 
            WHERE Id = @Id";

        // Maps a SQLite row to an Attraction model instance
        protected override Attraction MapFromReader(SqliteDataReader reader)
        {
            return new Attraction
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name"),
                // Description can be NULL, so we handle that safely
                Description = reader.IsDBNull("Description")
                    ? string.Empty
                    : reader.GetString("Description")
            };
        }

        // Adds the parameters required for INSERT and UPDATE SQL commands
        protected override void AddParameters(SqliteCommand command, Attraction attraction)
        {
            command.Parameters.AddWithValue("@Id", attraction.Id);
            command.Parameters.AddWithValue("@Name", attraction.Name);
            // Use empty string if Description is null
            command.Parameters.AddWithValue("@Description", attraction.Description ?? string.Empty);
        }

        // Attractions table does NOT use IsActive (no soft delete),
        // so we override GetAllAsync to return all rows instead of filtering.
        public override async Task<List<Attraction>> GetAllAsync()
        {
            var attractions = new List<Attraction>();

            // Open the SQLite connection
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // Get every row from the table
            var query = "SELECT * FROM Attractions";

            using var command = new SqliteCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            // Convert each row to an Attraction object
            while (await reader.ReadAsync())
            {
                attractions.Add(MapFromReader(reader));
            }

            return attractions;
        }

        // Override DeleteAsync because Attractions use HARD DELETE,
        // meaning records are removed completely instead of setting IsActive = 0
        public override async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM Attractions WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            // Execute deletion and check how many rows were affected
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
    }
}
