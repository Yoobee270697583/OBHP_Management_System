using Microsoft.Data.Sqlite;
using OBHP_Management_System.Models;
using System.Data;
using System.IO;
using System.Text;

namespace OBHP_Management_System.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            var dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataFolder);

            var dbPath = Path.Combine(dataFolder, "OBHP.db");
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var createTables = @"
                CREATE TABLE IF NOT EXISTS Visitors (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Email TEXT NOT NULL UNIQUE,
                    PhoneNum TEXT,
                    RegistrationDate TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Admins (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Email TEXT NOT NULL,
                    CreatedDate TEXT NOT NULL,
                    LastLoginDate TEXT,
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    JobTitle TEXT,
                    ProfilePicture TEXT
                );

                CREATE TABLE IF NOT EXISTS Events (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    EventDate TEXT NOT NULL,
                    Duration TEXT NOT NULL,
                    MaxCapacity INTEGER NOT NULL,
                    CurrentBookings INTEGER NOT NULL DEFAULT 0,
                    Price DECIMAL NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    Image TEXT
                );

                CREATE TABLE IF NOT EXISTS Bookings (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    VisitorId INTEGER NOT NULL,
                    EventId INTEGER NOT NULL,
                    BookingDate TEXT NOT NULL,
                    NumberOfTickets INTEGER NOT NULL,
                    TotalPrice DECIMAL NOT NULL,
                    Status TEXT NOT NULL DEFAULT 'Confirmed',
                    FOREIGN KEY (VisitorId) REFERENCES Visitors (Id),
                    FOREIGN KEY (EventId) REFERENCES Events (Id)
                );

                CREATE TABLE IF NOT EXISTS Attractions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Description TEXT
                );
            ";

            using var command = new SqliteCommand(createTables, connection);
            command.ExecuteNonQuery();

            SeedSampleData(connection);
        }

        private void SeedSampleData(SqliteConnection connection)
        {
            using var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Visitors", connection);
            var visitorCount = Convert.ToInt32(checkCommand.ExecuteScalar());

            if (visitorCount == 0)
            {
                var insertVisitors = @"
                    INSERT INTO Visitors (FirstName, LastName, Email, PhoneNum, RegistrationDate, IsActive) VALUES
                    ('John', 'Doe', 'john@example.com', '021-123-4567', datetime('now'), 1),
                    ('Jane', 'Smith', 'jane@example.com', '021-987-6543', datetime('now'), 1),
                    ('Mike', 'Johnson', 'mike@example.com', '021-555-0123', datetime('now'), 1),
                    ('Sarah', 'Williams', 'sarah@example.com', '021-777-8899', datetime('now'), 1);
                ";

                var insertAdmins = @"
                    INSERT INTO Admins (Username, PasswordHash, FirstName, LastName, Email, CreatedDate, IsActive, JobTitle) VALUES
                    ('admin', 'admin123', 'System', 'Administrator', 'admin@obhp.co.nz', datetime('now'), 1, 'System Admin'),
                    ('manager', 'manager123', 'Park', 'Manager', 'manager@obhp.co.nz', datetime('now'), 1, 'Park Manager');
                ";

                var insertAttractions = @"
                    INSERT INTO Attractions (Name, Description) VALUES
                    ('Museum', 'Maori & colonial history'),
                    ('Kiwi House', 'Nocturnal bird sanctuary'),
                    ('Bird Exhibits', 'Native bird aviaries'),
                    ('Reptile House', 'Native reptile encounters');
                ";

                using var visitorCmd = new SqliteCommand(insertVisitors, connection);
                using var adminCmd = new SqliteCommand(insertAdmins, connection);
                using var attractionCmd = new SqliteCommand(insertAttractions, connection);

                visitorCmd.ExecuteNonQuery();
                adminCmd.ExecuteNonQuery();
                attractionCmd.ExecuteNonQuery();
            }
        }

        // ==================== VISITOR METHODS ====================
        public List<Visitor> GetAllVisitors()
        {
            var visitors = new List<Visitor>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var query = "SELECT * FROM Visitors WHERE IsActive = 1";
            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                visitors.Add(MapVisitorFromReader(reader));
            }
            return visitors;
        }

        public Visitor? GetVisitorById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var query = "SELECT * FROM Visitors WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapVisitorFromReader(reader);
            }
            return null;
        }

        public Visitor? ValidateVisitorLogin(string email, string password)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var query = "SELECT * FROM Visitors WHERE Email = @email AND IsActive = 1";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@email", email);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapVisitorFromReader(reader);
            }
            return null;
        }

        // ==================== ADMIN METHODS ====================
        public List<Admin> GetAllAdmins()
        {
            var admins = new List<Admin>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var query = "SELECT * FROM Admins WHERE IsActive = 1";
            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                admins.Add(MapAdminFromReader(reader));
            }
            return admins;
        }

        public Admin? GetAdminById(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var query = "SELECT * FROM Admins WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapAdminFromReader(reader);
            }
            return null;
        }

        public Admin? ValidateAdminLogin(string username, string password)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var query = "SELECT * FROM Admins WHERE Username = @username AND PasswordHash = @password AND IsActive = 1";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@password", password);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var admin = MapAdminFromReader(reader);
                UpdateAdminLastLogin(admin.Id);
                return admin;
            }
            return null;
        }

        // ==================== ATTRACTION METHODS ====================
        public List<Attraction> GetAllAttractions()
        {
            var attractions = new List<Attraction>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var query = "SELECT * FROM Attractions";
            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                attractions.Add(new Attraction
                {
                    Id = reader.GetInt32("Id"),
                    Name = reader.GetString("Name"),
                    Description = reader.GetString("Description")
                });
            }
            return attractions;
        }

        // ==================== HELPER METHODS ====================
        private Visitor MapVisitorFromReader(SqliteDataReader reader)
        {
            return new Visitor
            {
                Id = reader.GetInt32("Id"),
                FirstName = reader.GetString("FirstName"),
                LastName = reader.GetString("LastName"),
                Email = reader.GetString("Email"),
                PhoneNum = reader.IsDBNull("PhoneNum") ? string.Empty : reader.GetString("PhoneNum"),
                RegistrationDate = DateTime.Parse(reader.GetString("RegistrationDate")),
                IsActive = reader.GetInt32("IsActive") == 1
            };
        }

        private Admin MapAdminFromReader(SqliteDataReader reader)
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

        private void UpdateAdminLastLogin(int adminId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var query = "UPDATE Admins SET LastLoginDate = @now WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@id", adminId);
            command.ExecuteNonQuery();
        }
    }
}

