using OBHP_Management_System.Models;
using OBHP_Management_System.Repositories.Interfaces;
using Microsoft.Data.Sqlite;
using System;
using System.Threading.Tasks;

namespace OBHP_Management_System.Repositories
{
    public class AdminRepository : BaseRepository<Admin>, IAdminRepository
    {
        public AdminRepository(string connectionString) : base(connectionString) { }

        protected override string TableName => "Admins";

        protected override string InsertQuery => @"
            INSERT INTO Admins (Username, PasswordHash, FirstName, LastName, Email, CreatedDate, IsActive, JobTitle) 
            VALUES (@Username, @PasswordHash, @FirstName, @LastName, @Email, @CreatedDate, @IsActive, @JobTitle);
            SELECT last_insert_rowid();";

        protected override string UpdateQuery => @"
            UPDATE Admins 
            SET Username = @Username, PasswordHash = @PasswordHash, FirstName = @FirstName, 
                LastName = @LastName, Email = @Email, JobTitle = @JobTitle, IsActive = @IsActive 
            WHERE Id = @Id";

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
                CreatedDate = DateTime.Parse(reader.GetString("CreatedDate")),
                LastLoginDate = reader.IsDBNull("LastLoginDate") ? DateTime.MinValue : DateTime.Parse(reader.GetString("LastLoginDate")),
                IsActive = reader.GetInt32("IsActive") == 1,
                JobTitle = reader.IsDBNull("JobTitle") ? string.Empty : reader.GetString("JobTitle"),
                ProfilePicture = reader.IsDBNull("ProfilePicture") ? string.Empty : reader.GetString("ProfilePicture")
            };
        }

        protected override void AddParameters(SqliteCommand command, Admin admin)
        {
            command.Parameters.AddWithValue("@Id", admin.Id);
            command.Parameters.AddWithValue("@Username", admin.Username);
            command.Parameters.AddWithValue("@PasswordHash", admin.PasswordHash);
            command.Parameters.AddWithValue("@FirstName", admin.FirstName);
            command.Parameters.AddWithValue("@LastName", admin.LastName);
            command.Parameters.AddWithValue("@Email", admin.Email);
            command.Parameters.AddWithValue("@CreatedDate", admin.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@IsActive", admin.IsActive ? 1 : 0);
            command.Parameters.AddWithValue("@JobTitle", admin.JobTitle);
        }

        public async Task<Admin?> ValidateLoginAsync(string username, string password)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM Admins WHERE Username = @username AND PasswordHash = @password AND IsActive = 1";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@password", password);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var admin = MapFromReader(reader);
                await UpdateLastLoginAsync(admin.Id);
                return admin;
            }
            return null;
        }

        public async Task UpdateLastLoginAsync(int adminId)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var query = "UPDATE Admins SET LastLoginDate = @now WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@id", adminId);
            await command.ExecuteNonQueryAsync();
        }
    }
}