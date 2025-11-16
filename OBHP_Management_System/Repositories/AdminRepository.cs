using Microsoft.Data.Sqlite;                       // SQLite data provider
using OBHP_Management_System.Models;              // Admin model class
using OBHP_Management_System.Repositories.Interfaces; // IAdminRepository interface
using System.Data;

namespace OBHP_Management_System.Repositories
{
    // Repository for working with Admin records in the database.
    // Inherits shared logic from BaseRepository<Admin> and implements IAdminRepository.
    public class AdminRepository : BaseRepository<Admin>, IAdminRepository
    {
        // Pass the connection string up to the BaseRepository constructor
        public AdminRepository(string connectionString) : base(connectionString) { }

        // The name of the table this repository works with
        protected override string TableName => "Admins";

        // SQL used when inserting a new Admin record.
        // Returns the new row's Id using last_insert_rowid().
        protected override string InsertQuery => @"
            INSERT INTO Admins (Username, PasswordHash, FirstName, LastName, Email, CreatedDate, IsActive, JobTitle) 
            VALUES (@Username, @PasswordHash, @FirstName, @LastName, @Email, @CreatedDate, @IsActive, @JobTitle);
            SELECT last_insert_rowid();";

        // SQL used when updating an existing Admin record.
        // Uses @Id to identify which row to update.
        protected override string UpdateQuery => @"
            UPDATE Admins 
            SET Username = @Username, PasswordHash = @PasswordHash, FirstName = @FirstName, 
                LastName = @LastName, Email = @Email, JobTitle = @JobTitle, IsActive = @IsActive 
            WHERE Id = @Id";

        // Maps a row from the SqliteDataReader into an Admin object.
        protected override Admin MapFromReader(SqliteDataReader reader)
        {
            return new Admin
            {
                Id = reader.GetInt32("Id"),
                Username = reader.GetString("Username"),
                PasswordHash = reader.GetString("PasswordHash"),
                FirstName = reader.GetString("FirstName"),
                LastName = reader.GetString("LastName"),
                Email = reader.GetString("Email"),
                // CreatedDate is stored as a string, so we parse it into DateTime
                CreatedDate = DateTime.Parse(reader.GetString("CreatedDate")),
                // LastLoginDate may be null, so we check for DB null first
                LastLoginDate = reader.IsDBNull("LastLoginDate")
                    ? DateTime.MinValue
                    : DateTime.Parse(reader.GetString("LastLoginDate")),
                // IsActive is stored as 0/1, convert to bool
                IsActive = reader.GetInt32("IsActive") == 1,
                // JobTitle may be null, fallback to empty string
                JobTitle = reader.IsDBNull("JobTitle")
                    ? string.Empty
                    : reader.GetString("JobTitle"),
                // ProfilePicture may be null, fallback to empty string
                ProfilePicture = reader.IsDBNull("ProfilePicture")
                    ? string.Empty
                    : reader.GetString("ProfilePicture")
            };
        }

        // Adds parameters for insert/update commands so SQL uses safe, parameterized values.
        protected override void AddParameters(SqliteCommand command, Admin admin)
        {
            command.Parameters.AddWithValue("@Id", admin.Id);
            command.Parameters.AddWithValue("@Username", admin.Username);
            command.Parameters.AddWithValue("@PasswordHash", admin.PasswordHash);
            command.Parameters.AddWithValue("@FirstName", admin.FirstName);
            command.Parameters.AddWithValue("@LastName", admin.LastName);
            command.Parameters.AddWithValue("@Email", admin.Email);
            // Store CreatedDate as formatted string
            command.Parameters.AddWithValue("@CreatedDate", admin.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"));
            // Convert bool IsActive to 0/1 for SQLite
            command.Parameters.AddWithValue("@IsActive", admin.IsActive ? 1 : 0);
            command.Parameters.AddWithValue("@JobTitle", admin.JobTitle);
        }

        // Validates admin login by checking username, password hash, and IsActive flag.
        public async Task<Admin?> ValidateLoginAsync(string username, string password)
        {
            // Create and open a new SQLite connection
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // Query to find an active admin with matching username and password hash
            var query = "SELECT * FROM Admins WHERE Username = @username AND PasswordHash = @password AND IsActive = 1";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@password", password);

            // Execute the query and check if we get a matching row
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var admin = MapFromReader(reader); // Convert DB row into Admin model
                return admin;
            }

            // No matching admin found – return null
            return null;
        }
    }
}
