namespace OBHP_Management_System.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public TimeSpan Duration { get; set; }
        public int MaxCapacity { get; set; }
        public int CurrentBookings { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public string Image { get; set; }

        // Computed Props
        public int AvailableSpots => MaxCapacity - CurrentBookings;
        public bool IsFull => CurrentBookings >= MaxCapacity;
        public string FormattedDate => EventDate.ToString("MMM dd, yyyy - h:mm tt");
        public string SafeImage =>
            string.IsNullOrEmpty(Image)
            ? "pack://application:,,,/Images/placeholder.png"
            : Image;

        public Event()
        {
            EventDate = DateTime.Now;
            IsActive = true;
            Duration = TimeSpan.FromHours(1);
        }

    }
}
