using OBHP_Management_System.Models;

namespace OBHP_Management_System.Services
{
    public static class SampleDataService
    {
        // Sample Visitors
        public static List<Visitor> GetSampleVisitors()
        {
            return new List<Visitor>
            {
                new Visitor
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john@example.com",
                    PhoneNum = "021-123-4567"
                },
                new Visitor
                {
                    Id = 2,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane@example.com",
                    PhoneNum = "021-987-6543"
                },
                new Visitor
                {
                    Id = 3,
                    FirstName = "Mike",
                    LastName = "Johnson",
                    Email = "mike@example.com",
                    PhoneNum = "021-555-0123"
                },
                new Visitor
                {
                    Id = 4,
                    FirstName = "Sarah",
                    LastName = "Williams",
                    Email = "sarah@example.com",
                    PhoneNum = "021-777-8899"
                }
            };
        }

        // Sample Admins
        public static List<Admin> GetSampleAdmins()
        {
            return new List<Admin>
            {
                new Admin
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "admin123", // Simple for development
                    FirstName = "System",
                    LastName = "Administrator",
                    Email = "admin@obhp.com",
                    LastLoginDate = DateTime.Now.AddHours(-2)
                },
                new Admin
                {
                    Id = 2,
                    Username = "manager",
                    PasswordHash = "manager123",
                    FirstName = "Park",
                    LastName = "Manager",
                    Email = "manager@obhp.com",
                    LastLoginDate = DateTime.Now.AddDays(-1)
                }
            };
        }

        // Simple authentication methods
        public static Visitor? ValidateVisitorLogin(string email, string password)
        {
            // Simple validation - in development, any password works
            return GetSampleVisitors().FirstOrDefault(v => v.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public static Admin? ValidateAdminLogin(string username, string password)
        {
            var admin = GetSampleAdmins().FirstOrDefault(a => a.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            // Simple validation - check if password matches (for development)
            if (admin != null && admin.PasswordHash == password)
            {
                admin.LastLoginDate = DateTime.Now;
                return admin;
            }
            return null;
        }

        // Get visitor by ID
        public static Visitor? GetVisitorById(int id)
        {
            return GetSampleVisitors().FirstOrDefault(v => v.Id == id);
        }

        // Get admin by ID  
        public static Admin? GetAdminById(int id)
        {
            return GetSampleAdmins().FirstOrDefault(a => a.Id == id);
        }
    }
}