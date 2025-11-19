using Microsoft.Data.Sqlite;

// DatabaseInitializer handles all startup database preparation, including creating
// required tables (Visitors, Admins, Events, Bookings, Attractions) and inserting
// default seed data when the tables are empty. This ensures the application has a
// fully initialized SQLite database with example records on first run.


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
                    PasswordHash TEXT NOT NULL,
                    RegistrationDate TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    Interests TEXT DEFAULT ''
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

                CREATE TABLE IF NOT EXISTS Visits (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    VisitorId INTEGER NOT NULL,
                    VisitDate TEXT NOT NULL,
                    VisitType TEXT NOT NULL DEFAULT 'General',
                    NumberOfGuests INTEGER NOT NULL DEFAULT 1,
                    PricePerGuest REAL NOT NULL DEFAULT 15.00,
                    IsCompleted INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (VisitorId) REFERENCES Visitors(Id) ON DELETE CASCADE
                );
            ";

            using var command = new SqliteCommand(createTables, connection);
            await command.ExecuteNonQueryAsync();
        }

        private async Task SeedDataAsync()
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            System.Diagnostics.Debug.WriteLine("🌱 Checking database for seed data...");

            await SeedVisitorsAsync(connection);
            await SeedAdminsAsync(connection);
            await SeedEventsAsync(connection);
            await SeedAttractionsAsync(connection);
            await SeedVisitsAsync(connection);
            await SeedBookingsAsync(connection);

            System.Diagnostics.Debug.WriteLine("✅ Database initialization complete!");
        }
        private async Task SeedBookingsAsync(SqliteConnection connection)
        {
            using var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Bookings", connection);
            var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            if (count == 0)
            {
                System.Diagnostics.Debug.WriteLine("🌱 Seeding Bookings...");

                var insertBookings = @"
                    INSERT INTO Bookings (VisitorId, EventId, BookingDate, NumberOfTickets, TotalPrice, Status) VALUES
                    (1, 1, datetime('now', '-5 days'), 2, 50.00, 'Confirmed'),
                    (1, 3, datetime('now', '-3 days'), 1, 15.00, 'Confirmed'),
                    (2, 2, datetime('now', '-7 days'), 2, 40.00, 'Confirmed'),
                    (2, 4, datetime('now', '-2 days'), 3, 36.00, 'Confirmed'),
                    (3, 5, datetime('now', '-6 days'), 1, 45.00, 'Confirmed'),
                    (3, 1, datetime('now', '-1 days'), 2, 50.00, 'Pending'),
                    (4, 6, datetime('now', '-4 days'), 4, 32.00, 'Confirmed'),
                    (4, 3, datetime('now', '-8 days'), 2, 30.00, 'Confirmed');
                ";

                using var command = new SqliteCommand(insertBookings, connection);
                await command.ExecuteNonQueryAsync();

                System.Diagnostics.Debug.WriteLine("   ✅ 8 Bookings seeded");

            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"   ℹ️ Bookings table already has {count} records, skipping seed");

            }
        }
        private async Task SeedVisitorsAsync(SqliteConnection connection)
        {
            using var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Visitors", connection);
            var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            if (count == 0)
            {
                System.Diagnostics.Debug.WriteLine("🌱 Seeding Visitors...");

                var insertVisitors = @"
                    INSERT INTO Visitors (FirstName, LastName, Email, PhoneNum, PasswordHash, RegistrationDate, IsActive, Interests) VALUES
                    ('John', 'Doe', 'john@example.com', '021-123-4567', 'password123', datetime('now'), 1, 'Kiwi Conservation, Native Bird Watching'),
                    ('Jane', 'Smith', 'jane@example.com', '021-987-6543', 'password123', datetime('now'), 1, 'Māori Culture & History, Guided Educational Tours'),
                    ('Mike', 'Johnson', 'mike@example.com', '021-555-0123', 'password123', datetime('now'), 1, 'Nature Photography, Hiking & Trails'),
                    ('Sarah', 'Williams', 'sarah@example.com', '021-777-8899', 'password123', datetime('now'), 1, 'Family Activities, Conservation Programs');
                ";

                using var command = new SqliteCommand(insertVisitors, connection);
                await command.ExecuteNonQueryAsync();

                System.Diagnostics.Debug.WriteLine("   ✅ 4 Visitors seeded");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"   ℹ️ Visitors table already has {count} records, skipping seed");
            }
        }
        private async Task SeedAdminsAsync(SqliteConnection connection)
        {
            using var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Admins", connection);
            var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            if (count == 0)
            {
                System.Diagnostics.Debug.WriteLine("🌱 Seeding Admins...");

                var insertAdmins = @"
                    INSERT INTO Admins (Username, PasswordHash, FirstName, LastName, Email, CreatedDate, IsActive, JobTitle) VALUES
                    ('admin', 'admin123', 'System', 'Administrator', 'admin@obhp.co.nz', datetime('now'), 1, 'System Admin'),
                    ('manager', 'manager123', 'Park', 'Manager', 'manager@obhp.co.nz', datetime('now'), 1, 'Park Manager');
                ";

                using var command = new SqliteCommand(insertAdmins, connection);
                await command.ExecuteNonQueryAsync();

                System.Diagnostics.Debug.WriteLine("   ✅ 2 Admins seeded");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"   ℹ️ Admins table already has {count} records, skipping seed");
            }
        }
        private async Task SeedEventsAsync(SqliteConnection connection)
        {
            using var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Events", connection);
            var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            if (count == 0)
            {
                System.Diagnostics.Debug.WriteLine("🌱 Seeding Events...");

                var insertEvents = @"
                    INSERT INTO Events (Title, Description, EventDate, Duration, MaxCapacity, CurrentBookings, Price, IsActive, Image) VALUES
                    ('Kiwi House Night Tour', 'See our nocturnal kiwis in action during this exclusive evening experience', datetime('now', '+7 days', '19 hours'), '02:00:00', 20, 12, 25.00, 1, 'pack://application:,,,/Images/FeaturedEvent/KiwiHouseNightTour.png'),
                    ('Reptile Encounter', 'Get up close with native reptiles and learn about conservation', datetime('now', '+8 days', '18 hours'), '01:30:00', 15, 8, 20.00, 1, 'pack://application:,,,/Images/FeaturedEvent/ReptileEncounter.png'),
                    ('Heritage Museum Tour', 'Discover the rich Māori and colonial history of the region', datetime('now', '+5 days', '10 hours'), '01:00:00', 30, 18, 15.00, 1, 'pack://application:,,,/Images/FeaturedEvent/HeritageMuseum.png'),
                    ('Bird Feeding Experience', 'Help feed our native birds and learn about conservation efforts', datetime('now', '+6 days', '14 hours'), '00:45:00', 25, 5, 12.00, 1, ''),
                    ('Photography Workshop', 'Learn wildlife photography techniques with our expert guides', datetime('now', '+10 days', '9 hours'), '03:00:00', 12, 8, 45.00, 1, ''),
                    ('Children''s Nature Walk', 'Family-friendly guided walk perfect for young explorers', datetime('now', '+9 days', '11 hours'), '01:00:00', 20, 15, 8.00, 1, '');
                ";

                using var command = new SqliteCommand(insertEvents, connection);
                await command.ExecuteNonQueryAsync();

                System.Diagnostics.Debug.WriteLine("   ✅ 6 Events seeded");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"   ℹ️ Events table already has {count} records, skipping seed");
            }
        }
        private async Task SeedAttractionsAsync(SqliteConnection connection)
        {
            using var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Attractions", connection);
            var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            if (count == 0)
            {
                System.Diagnostics.Debug.WriteLine("🌱 Seeding Attractions...");

                var insertAttractions = @"
                    INSERT INTO Attractions (Name, Description) VALUES
                    ('Museum', 'Maori & colonial history'),
                    ('Kiwi House', 'Nocturnal bird sanctuary'),
                    ('Bird Exhibits', 'Native bird aviaries'),
                    ('Reptile House', 'Native reptile encounters');
                ";

                using var command = new SqliteCommand(insertAttractions, connection);
                await command.ExecuteNonQueryAsync();

                System.Diagnostics.Debug.WriteLine("   ✅ 4 Attractions seeded");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"   ℹ️ Attractions table already has {count} records, skipping seed");
            }
        }
        private async Task SeedVisitsAsync(SqliteConnection connection)
        {
            using var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Visits", connection);
            var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            if (count == 0)
            {
                System.Diagnostics.Debug.WriteLine("🌱 Seeding Visits...");

                var insertVisits = @"
                    INSERT INTO Visits (VisitorId, VisitDate, VisitType, NumberOfGuests, IsCompleted) VALUES
                    (1, datetime('now', '-30 days'), 'General', 2, 1),
                    (1, datetime('now', '-15 days'), 'General', 1, 1),
                    (2, datetime('now', '-25 days'), 'Educational', 1, 1),
                    (2, datetime('now', '-10 days'), 'General', 3, 1),
                    (3, datetime('now', '-20 days'), 'Group Tour', 5, 1),
                    (3, datetime('now', '-5 days'), 'General', 2, 1),
                    (4, datetime('now', '-18 days'), 'General', 1, 1),
                    (4, datetime('now', '-3 days'), 'Educational', 2, 0),
                    (1, datetime('now', '+2 days'), 'General', 2, 0),
                    (2, datetime('now', '+5 days'), 'Group Tour', 4, 0);
                ";

                using var command = new SqliteCommand(insertVisits, connection);
                await command.ExecuteNonQueryAsync();

                System.Diagnostics.Debug.WriteLine("   ✅ 10 Visits seeded");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"   ℹ️ Visits table already has {count} records, skipping seed");
            }
        }
    }
}