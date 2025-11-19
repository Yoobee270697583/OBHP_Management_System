namespace OBHP_Management_System.Models
{
    public class Visitor
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNum { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }
        public string Interests { get; set; } = string.Empty; // Comma Seperated list of interests
        public string FullName => $"{FirstName} {LastName}";
        public Visitor()
        {
            RegistrationDate = DateTime.Now;
            IsActive = true;
        }
    }
}
