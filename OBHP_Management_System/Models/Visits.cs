namespace OBHP_Management_System.Models
{
    /// <summary>
    ///  Represents a general park visit (not event-specific)
    /// </summary>
    public class Visits
    {
        public int Id { get; set; }
        public int VisitorId { get; set; }
        public DateTime VisitDate { get; set; }
        public string VisitType { get; set; } = "General"; // General, Educational, Group Tour
        public int NumberOfGuests { get; set; } = 1; // Including the visitor
        public string? Notes { get; set; }
        public bool IsCompleted { get; set; }

        // Navigation Properties
        public Visitor? Visitor { get; set; }

        public Visits()
        {
            IsCompleted = false;
        }
    }
}
