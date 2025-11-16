using OBHP_Management_System.Repositories;
using OBHP_Management_System.Repositories.Interfaces;
using System.IO;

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

        public DatabaseService()
        {
            var dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataFolder);

            var dbPath = Path.Combine(dataFolder, "OBHP.db");
            _connectionString = $"Data Source={dbPath}";

            // ✅ CRITICAL FIX: Initialize database SYNCHRONOUSLY before creating repositories
            InitializeDatabaseSync();

            // Initialize repositories AFTER database is ready
            Visitors = new VisitorRepository(_connectionString);
            Admins = new AdminRepository(_connectionString);
            Events = new EventRepository(_connectionString);
            Attractions = new AttractionRepository(_connectionString);
            Bookings = new BookingRepository(_connectionString);
        }

        private void InitializeDatabaseSync()
        {
            try
            {
                var initializer = new DatabaseInitializer(_connectionString);
                // Use .GetAwaiter().GetResult() to wait for async operation synchronously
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