using Microsoft.Data.Sqlite;
using System;
using System.Threading.Tasks;

namespace OBHP_Management_System.Services
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;

        public DatabaseInitializer(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task InitializeAsync()
        {
            await CreateTablesAsync();
            await SeedDataAsync();
        }

        private async Task CreateTablesAsync()
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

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
            await command.ExecuteNonQueryAsync();
        }

        private async Task SeedDataAsync()
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            using var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Visitors", connection);
            var visitorCount = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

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

                await visitorCmd.ExecuteNonQueryAsync();
                await adminCmd.ExecuteNonQueryAsync();
                await attractionCmd.ExecuteNonQueryAsync();
            }
        }
    }
}