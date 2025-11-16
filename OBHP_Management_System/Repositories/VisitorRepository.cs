using Microsoft.Data.Sqlite;
using OBHP_Management_System.Models;
using OBHP_Management_System.Repositories.Interfaces;
using System.Data;

namespace OBHP_Management_System.Repositories
{
    public class VisitorRepository : BaseRepository<Visitor>, IVisitorRepository
    {
        public VisitorRepository(string connectionString) : base(connectionString) { }

        protected override string TableName => "Visitors";

        protected override string InsertQuery => @"
            INSERT INTO Visitors (FirstName, LastName, Email, PhoneNum, PasswordHash ,RegistrationDate, IsActive) 
            VALUES (@FirstName, @LastName, @Email, @PhoneNum, @PasswordHash ,@RegistrationDate, @IsActive);
            SELECT last_insert_rowid();";

        protected override string UpdateQuery => @"
            UPDATE Visitors 
            SET FirstName = @FirstName, LastName = @LastName, Email = @Email, 
                PhoneNum = @PhoneNum, PasswordHash = @PasswordHash, IsActive = @IsActive 
            WHERE Id = @Id";

        protected override Visitor MapFromReader(SqliteDataReader reader)
        {
            return new Visitor
            {
                Id = reader.GetInt32("Id"),
                FirstName = reader.GetString("FirstName"),
                LastName = reader.GetString("LastName"),
                Email = reader.GetString("Email"),
                PhoneNum = reader.IsDBNull("PhoneNum") ? string.Empty : reader.GetString("PhoneNum"),
                PasswordHash = reader.IsDBNull("PasswordHash") ? string.Empty : reader.GetString("PasswordHash"),
                RegistrationDate = DateTime.Parse(reader.GetString("RegistrationDate")),
                IsActive = reader.GetInt32("IsActive") == 1
            };
        }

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
        }

        public async Task<Visitor?> ValidateLoginAsync(string email, string password)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // For visitors, we're just checking email exists and is active
            // In a real app, you'd have password validation here too
            var query = "SELECT * FROM Visitors WHERE Email = @email AND PasswordHash = @password AND IsActive = 1";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@password", password);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapFromReader(reader);
            }
            return null;
        }

        // Check if email already exists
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
            return null;
        }
    }
}