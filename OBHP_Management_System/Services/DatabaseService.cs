using OBHP_Management_System.Repositories;
using OBHP_Management_System.Repositories.Interfaces;
using System.IO;

// DatabaseService sets up the SQLite database file, runs the initialization/seed steps,
// and constructs all repository classes. It acts as the central access point for all
// database operations in the application.


namespace OBHP_Management_System.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public IVisitorRepository Visitors { get; }
        public IAdminRepository Admins { get; }
        public IEventRepository Events { get; }
        public IAttractionRepository Attractions { get; }
        public IBookingRepository Bookings { get; }
        public IVisitRepository Visits { get; }

        public DatabaseService()
        {
            // Set path for DB file
            var dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataFolder);

            var dbPath = Path.Combine(dataFolder, "OBHP.db");
            _connectionString = $"Data Source={dbPath}";

            InitializeDatabaseSync();

            // Initialize repositories AFTER database is ready
            Visitors = new VisitorRepository(_connectionString);
            Admins = new AdminRepository(_connectionString);
            Events = new EventRepository(_connectionString);
            Attractions = new AttractionRepository(_connectionString);
            Bookings = new BookingRepository(_connectionString);
            Visits = new VisitRepository(_connectionString);
        }

        private void InitializeDatabaseSync()
        {
            try
            {
                var initializer = new DatabaseInitializer(_connectionString);
                initializer.InitializeAsync().GetAwaiter().GetResult();
                System.Diagnostics.Debug.WriteLine("✅ Database initialized successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Database initialization failed: {ex.Message}");
                throw;
            }
        }
    }
}