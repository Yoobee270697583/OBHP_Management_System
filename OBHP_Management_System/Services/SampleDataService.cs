using OBHP_Management_System.Models;

namespace OBHP_Management_System.Services
{
    public static class SampleDataService
    {
        private static readonly DatabaseService _database = new();
        private static readonly AuthenticationService _authService = new();
        // Sample Visitors
        public static List<Visitor> GetSampleVisitors()
        {
            return _database.GetAllVisitors();
        }

        // Sample Admins
        public static List<Admin> GetSampleAdmins()
        {
            return _database.GetAllAdmins();
        }

        // Simple authentication methods
        public static Visitor? ValidateVisitorLogin(string email, string password)
        {
            return _authService.LoginVisitor(email, password);
        }

        public static Admin? ValidateAdminLogin(string username, string password)
        {
            return _authService.LoginAdmin(username, password);
        }

        // Get visitor by ID
        public static Visitor? GetVisitorById(int id)
        {
            return _database.GetVisitorById(id);
        }

        // Get admin by ID  
        public static Admin? GetAdminById(int id)
        {
            return _database.GetAdminById(id);
        }
    }
}