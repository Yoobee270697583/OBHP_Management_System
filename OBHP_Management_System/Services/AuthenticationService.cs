using OBHP_Management_System.Models;

namespace OBHP_Management_System.Services
{
    public class AuthenticationService
    {
        private readonly DatabaseService _databaseService;

        public AuthenticationService()
        {
            _databaseService = new DatabaseService();
        }

        // ==================== VISITOR AUTHENTICATION ====================
        /// <summary>
        /// Authenticates a visitor with email and password
        /// </summary>
        /// <param name="email">Visitor's email address</param>
        /// <param name="password">Password (currently not validated for simplicity)</param>
        /// <returns>Visitor object if found and active, null otherwise</returns>
        public Visitor? LoginVisitor(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return _databaseService.ValidateVisitorLogin(email, password);
        }

        /// <summary>
        /// Registers a new visitor (for future use)
        /// </summary>
        /// <param name="visitor">Visitor to register</param>
        /// <returns>True if registration successful</returns>
        public bool RegisterVisitor(Visitor visitor)
        {
            // For now, just validate that email doesn't exist
            if (string.IsNullOrWhiteSpace(visitor.Email))
                return false;

            // Check if email already exists
            var existingVisitor = _databaseService.ValidateVisitorLogin(visitor.Email, "");
            if (existingVisitor != null)
                return false; // Email already exists

            // In a real app, you'd add the visitor to the database here
            // For now, just return true
            return true;
        }

        /// <summary>
        /// Checks if an email is available for registration
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <returns>True if email is available</returns>
        public bool IsEmailAvailable(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var existingVisitor = _databaseService.ValidateVisitorLogin(email, "");
            return existingVisitor == null;
        }

        // ==================== ADMIN AUTHENTICATION ====================
        /// <summary>
        /// Authenticates an admin with username and password
        /// </summary>
        /// <param name="username">Admin username</param>
        /// <param name="password">Admin password</param>
        /// <returns>Admin object if credentials are valid, null otherwise</returns>
        public Admin? LoginAdmin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            return _databaseService.ValidateAdminLogin(username, password);
        }

        // ==================== GENERAL METHODS ====================
        /// <summary>
        /// Gets a visitor by ID (useful for session management)
        /// </summary>
        /// <param name="visitorId">Visitor ID</param>
        /// <returns>Visitor if found, null otherwise</returns>
        public Visitor? GetVisitorById(int visitorId)
        {
            return _databaseService.GetVisitorById(visitorId);
        }

        /// <summary>
        /// Gets an admin by ID (useful for session management)
        /// </summary>
        /// <param name="adminId">Admin ID</param>
        /// <returns>Admin if found, null otherwise</returns>
        public Admin? GetAdminById(int adminId)
        {
            return _databaseService.GetAdminById(adminId);
        }

        /// <summary>
        /// Validates email format (basic validation)
        /// </summary>
        /// <param name="email">Email to validate</param>
        /// <returns>True if email format is valid</returns>
        public bool IsValidEmailFormat(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// For development/demo purposes - gets test login credentials
        /// </summary>
        /// <returns>Dictionary of test credentials</returns>
        public Dictionary<string, string> GetTestCredentials()
        {
            return new Dictionary<string, string>
            {
                // Visitors (email -> any password works)
                { "john@example.com", "any_password" },
                { "jane@example.com", "any_password" },
                { "mike@example.com", "any_password" },
                { "sarah@example.com", "any_password" },
                
                // Admins (username -> password)
                { "admin", "admin123" },
                { "manager", "manager123" }
            };
        }
    }
}
