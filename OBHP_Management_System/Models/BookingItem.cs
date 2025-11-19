namespace OBHP_Management_System.Models
{
    /// <summary>
    /// Unified wrapper for displaying both Event Bookings and Park Visits
    /// </summary>
    public class BookingItem
    {
        public BookingItemType Type { get; set; }
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string FormattedDate { get; set; } = string.Empty;
        public int Quantity { get; set; } // Tickets or Guests
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string QuantityLabel { get; set; } = string.Empty; // "Tickets" or "Guests"

        // Original objects for reference
        public Booking? OriginalBooking { get; set; }
        public Visit? OriginalVisit { get; set; }

        // ✅ Add CanCancel property
        public bool CanCancel => Date > DateTime.Now &&
                                 (Status != "Cancelled" && Status != "Completed");

        // Factory methods
        public static BookingItem FromBooking(Booking booking)
        {
            return new BookingItem
            {
                Type = BookingItemType.EventBooking,
                Id = booking.Id,
                Title = booking.EventTitle,
                Date = booking.Event?.EventDate ?? DateTime.MinValue,
                FormattedDate = booking.Event?.FormattedDate ?? string.Empty,
                Quantity = booking.NumberOfTickets,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status,
                Image = booking.Event?.Image ?? string.Empty,
                QuantityLabel = "Tickets",
                OriginalBooking = booking
            };
        }

        public static BookingItem FromVisit(Visit visit)
        {
            return new BookingItem
            {
                Type = BookingItemType.ParkVisit,
                Id = visit.Id,
                Title = $"Park Visit - {visit.VisitType}",
                Date = visit.VisitDate,
                FormattedDate = visit.FormattedDate,
                Quantity = visit.NumberOfGuests,
                TotalPrice = visit.TotalPrice,
                Status = visit.IsCompleted ? "Completed" : "Upcoming",
                Image = string.Empty, // No default image needed
                QuantityLabel = "Guests",
                OriginalVisit = visit
            };
        }
    }

    public enum BookingItemType
    {
        EventBooking,
        ParkVisit
    }
}