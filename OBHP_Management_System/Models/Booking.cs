namespace OBHP_Management_System.Models
{
    public class Booking
    {
        public int Id { get; set; } // Booking Id
        public int VisitorId { get; set; } // Links to Visitor.Id
        public int EventId { get; set; } // Links to Event.Id
        public DateTime BookingDate { get; set; } // When was the event booked?
        public int NumberOfTickets { get; set; } // Number of tickets needed
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Confirmed"; // Confirmed, Cancelled, Pending

        // Navigation properties / relationships
        public Visitor? Visitor { get; set; }
        public Event? Event { get; set; }

        // Computed Properties
        public string VisitorFullName => Visitor?.FullName ?? "Unknown Visitor";
        public string EventTitle => Event?.Title ?? "Unknown Event";

        public Booking()
        {
            BookingDate = DateTime.Now;
            NumberOfTickets = 1;
        }
    }
}
