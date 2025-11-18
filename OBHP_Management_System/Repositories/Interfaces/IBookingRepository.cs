using OBHP_Management_System.Models;

namespace OBHP_Management_System.Repositories.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<List<Booking>> GetBookingsByVisitorIdAsync(int visitorId);
        Task<List<Booking>> GetBookingsByEventIdAsync(int eventId);
        Task<Booking?> GetBookingWithDetailsAsync(int bookingId);
        Task<bool> HasActiveBookingAsync(int visitorId, int eventId);

    }
}
