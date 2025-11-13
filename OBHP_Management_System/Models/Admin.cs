namespace OBHP_Management_System.Models
{
    public class Admin
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime LastLoginDate { get; set; }
        public bool IsActive { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string ProfilePicture { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}";

        public Admin()
        {
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
    }
}