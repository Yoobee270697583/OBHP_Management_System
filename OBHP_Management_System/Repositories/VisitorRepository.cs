using Microsoft.Data.Sqlite;                           // SQLite provider
using OBHP_Management_System.Models;                  // Visitor model class
using OBHP_Management_System.Repositories.Interfaces; // IVisitorRepository interface
using System.Data;

namespace OBHP_Management_System.Repositories
{
    // Repository for managing Visitor records.
    // Inherits common CRUD behavior from BaseRepository<Visitor> and adds
    // visitor-specific methods like login validation and email checks.
    public class VisitorRepository : BaseRepository<Visitor>, IVisitorRepository
    {
        // Pass the connection string up to the base repository
        public VisitorRepository(string connectionString) : base(connectionString) { }

        // Table name in the SQLite database
        protected override string TableName => "Visitors";

        // SQL used to insert a new Visitor into the database, then return its Id
        protected override string InsertQuery => @"
            INSERT INTO Visitors (FirstName, LastName, Email, PhoneNum, PasswordHash, RegistrationDate, IsActive, Interests) 
            VALUES (@FirstName, @LastName, @Email, @PhoneNum, @PasswordHash, @RegistrationDate, @IsActive, @Interests);
            SELECT last_insert_rowid();";

        // SQL used to update an existing Visitor
        protected override string UpdateQuery => @"
            UPDATE Visitors 
            SET FirstName = @FirstName, LastName = @LastName, Email = @Email, 
                PhoneNum = @PhoneNum, PasswordHash = @PasswordHash, IsActive = @IsActive, Interests = @Interests 
            WHERE Id = @Id";

        // Maps a SQLite row into a Visitor model
        protected override Visitor MapFromReader(SqliteDataReader reader)
        {
            return new Visitor
            {
                Id = reader.GetInt32("Id"),
                FirstName = reader.GetString("FirstName"),
                LastName = reader.GetString("LastName"),
                Email = reader.GetString("Email"),
                // PhoneNum can be null in the database
                PhoneNum = reader.IsDBNull("PhoneNum")
                    ? string.Empty
                    : reader.GetString("PhoneNum"),
                // PasswordHash can also be null
                PasswordHash = reader.IsDBNull("PasswordHash")
                    ? string.Empty
                    : reader.GetString("PasswordHash"),
                RegistrationDate = DateTime.Parse(reader.GetString("RegistrationDate")),
                // SQLite stores bools as 0/1
                IsActive = reader.GetInt32("IsActive") == 1,
                // Interests can be null or empty
                Interests = reader.IsDBNull("Interests")
                    ? string.Empty
                    : reader.GetString("Interests")
            };
        }

        // Adds parameters to SQL commands for INSERT/UPDATE
        protected override void AddParameters(SqliteCommand command, Visitor visitor)
        {
            command.Parameters.AddWithValue("@Id", visitor.Id);
            command.Parameters.AddWithValue("@FirstName", visitor.FirstName);
            command.Parameters.AddWithValue("@LastName", visitor.LastName);
            command.Parameters.AddWithValue("@Email", visitor.Email);
            command.Parameters.AddWithValue("@PhoneNum", visitor.PhoneNum ?? string.Empty);
            command.Parameters.AddWithValue("@PasswordHash", visitor.PasswordHash);
            command.Parameters.AddWithValue("@RegistrationDate", visitor.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@IsActive", visitor.IsActive ? 1 : 0);
            command.Parameters.AddWithValue("@Interests", visitor.Interests ?? string.Empty);
        }

        // Validates a visitor login by checking email + password + IsActive flag
        public async Task<Visitor?> ValidateLoginAsync(string email, string password)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // Checks for matching email, password hash, and active account
            var query = "SELECT * FROM Visitors WHERE Email = @email AND PasswordHash = @password AND IsActive = 1";
            using var command = new SqliteCommand(query, connection);

            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@password", password);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapFromReader(reader); // Convert DB row → Visitor object
            }

            return null; // No matching visitor
        }

        // Check if a visitor account already exists with the given email
        public async Task<Visitor?> GetByEmailAsync(string email)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM Visitors WHERE Email = @email";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@email", email);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapFromReader(reader);
            }

            return null; // Email does not exist
        }
    }
}
