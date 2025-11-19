using Microsoft.Data.Sqlite;
using OBHP_Management_System.Models;
using OBHP_Management_System.Repositories.Interfaces;

namespace OBHP_Management_System.Repositories
{
    public class VisitRepository : BaseRepository<Visit>, IVisitRepository
    {
        public VisitRepository(string connectionString) : base(connectionString) { }

        // Name of the table this repository works with
        protected override string TableName => "Visits";

        // SQL used to insert a new Visit and return its new id
        protected override string InsertQuery => @"
            INSERT INTO Visits (VisitorId, VisitDate, VisitType, NumberOfGuests, PricePerGuest, IsCompleted)
            VALUES (@VisitorId, @VisitDate, @VisitType, @NumberOfGuests, @PricePerGuest, @IsCompleted);
            SELECT last_insert_rowid();";

        // SQL used to update an existing visit
        protected override string UpdateQuery => @"
            UPDATE Visits   
            SET VisitorId = @VisitorId, 
                VisitDate = @VisitDate, 
                VisitType = @VisitType, 
                NumberOfGuests = @NumberOfGuests,
                PricePerGuest = @PricePerGuest,
                IsCompleted = @IsCompleted
            WHERE Id = @Id";

        // Maps database row into a Visit Object
        protected override Visit MapFromReader(SqliteDataReader reader)
        {
            return new Visit
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                VisitorId = reader.GetInt32(reader.GetOrdinal("VisitorId")),
                VisitDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("VisitDate"))),
                VisitType = reader.GetString(reader.GetOrdinal("VisitType")),
                NumberOfGuests = reader.GetInt32(reader.GetOrdinal("NumberOfGuests")),
                PricePerGuest = reader.GetDecimal(reader.GetOrdinal("PricePerGuest")),
                IsCompleted = reader.GetInt32(reader.GetOrdinal("IsCompleted")) == 1
            };
        }

        // Adds parameters for INSERT/UPDATE commands from the Visit object
        protected override void AddParameters(SqliteCommand command, Visit visit)
        {
            command.Parameters.AddWithValue("@Id", visit.Id);
            command.Parameters.AddWithValue("@VisitorId", visit.VisitorId);
            command.Parameters.AddWithValue("@VisitDate", visit.VisitDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@VisitType", visit.VisitType);
            command.Parameters.AddWithValue("@NumberOfGuests", visit.NumberOfGuests);
            command.Parameters.AddWithValue("@PricePerGuest", visit.PricePerGuest);
            command.Parameters.AddWithValue("@IsCompleted", visit.IsCompleted ? 1 : 0);
        }

        // ✅ OVERRIDE DeleteAsync to perform hard delete (Visits don't have IsActive)
        public override async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM Visits WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        // ✅ OVERRIDE GetAllAsync to remove IsActive filter
        public override async Task<List<Visit>> GetAllAsync()
        {
            var visits = new List<Visit>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"
                SELECT 
                    v.Id, 
                    v.VisitorId, 
                    v.VisitDate, 
                    v.VisitType, 
                    v.NumberOfGuests,
                    v.PricePerGuest,
                    v.IsCompleted,
                    vis.FirstName,
                    vis.LastName,
                    vis.Email
                FROM Visits v
                INNER JOIN Visitors vis ON v.VisitorId = vis.Id
                ORDER BY v.VisitDate DESC";

            using var command = new SqliteCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var visit = MapFromReader(reader);

                // Populate the Visitor navigation property
                visit.Visitor = new Visitor
                {
                    Id = visit.VisitorId,
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                };

                visits.Add(visit);
            }

            return visits;
        }

        public async Task<List<Visit>> GetVisitsByVisitorIdAsync(int visitorId)
        {
            var visits = new List<Visit>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"
                SELECT 
                    v.Id, 
                    v.VisitorId, 
                    v.VisitDate, 
                    v.VisitType, 
                    v.NumberOfGuests,
                    v.PricePerGuest,
                    v.IsCompleted,
                    vis.FirstName,
                    vis.LastName,
                    vis.Email
                FROM Visits v
                INNER JOIN Visitors vis ON v.VisitorId = vis.Id
                WHERE v.VisitorId = @VisitorId
                ORDER BY v.VisitDate DESC";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@VisitorId", visitorId);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var visit = MapFromReader(reader);

                // Populate the Visitor navigation property
                visit.Visitor = new Visitor
                {
                    Id = visit.VisitorId,
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                };

                visits.Add(visit);
            }

            return visits;
        }
    }
}