namespace OBHP_Management_System.Models
{
    /// <summary>
    /// Represents a selectable interest option in the registration form
    /// </summary>
    public class InterestOption
    {
        public string Name { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
        public string Icon { get; set; } = "🌿";
    }
}
