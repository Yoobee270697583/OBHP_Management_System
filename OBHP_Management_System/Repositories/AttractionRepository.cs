using Microsoft.Data.Sqlite;
using OBHP_Management_System.Models;
using OBHP_Management_System.Repositories.Interfaces;
using System.Data;

namespace OBHP_Management_System.Repositories
{
    public class AttractionRepository : BaseRepository<Attraction>, IAttractionRepository
    {
        public AttractionRepository(string connectionString) : base(connectionString) { }

        protected override string TableName => "Attractions";

        protected override string InsertQuery => @"
            INSERT INTO Attractions (Name, Description) 
            VALUES (@Name, @Description);
            SELECT last_insert_rowid();";

        protected override string UpdateQuery => @"
            UPDATE Attractions 
            SET Name = @Name, Description = @Description 
            WHERE Id = @Id";

        protected override Attraction MapFromReader(SqliteDataReader reader)
        {
            return new Attraction
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name"),
                Description = reader.IsDBNull("Description") ? string.Empty : reader.GetString("Description")
            };
        }

        protected override void AddParameters(SqliteCommand command, Attraction attraction)
        {
            command.Parameters.AddWithValue("@Id", attraction.Id);
            command.Parameters.AddWithValue("@Name", attraction.Name);
            command.Parameters.AddWithValue("@Description", attraction.Description ?? string.Empty);
        }

        // Override GetAllAsync since Attractions don't have IsActive column
        public override async Task<List<Attraction>> GetAllAsync()
        {
            var attractions = new List<Attraction>();
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM Attractions";
            using var command = new SqliteCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                attractions.Add(MapFromReader(reader));
            }
            return attractions;
        }

        // Override DeleteAsync for hard delete since no IsActive column
        public override async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM Attractions WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
    }
}