using OBHP_Management_System.Repositories;
using OBHP_Management_System.Repositories.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;

namespace OBHP_Management_System.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public IVisitorRepository Visitors { get; }
        public IAdminRepository Admins { get; }

        public DatabaseService()
        {
            var dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataFolder);

            var dbPath = Path.Combine(dataFolder, "OBHP.db");
            _connectionString = $"Data Source={dbPath}";

            // Initialize repositories
            Visitors = new VisitorRepository(_connectionString);
            Admins = new AdminRepository(_connectionString);

            // Initialize database
            _ = Task.Run(async () => 
            {
                var initializer = new DatabaseInitializer(_connectionString);
                await initializer.InitializeAsync();
            });
        }
    }
}