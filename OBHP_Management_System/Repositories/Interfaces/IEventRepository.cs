using OBHP_Management_System.Models;

namespace OBHP_Management_System.Repositories.Interfaces
{
    public interface IEventRepository : IRepository<Event>
    {
        Task<List<Event>> GetActiveEventsAsync();
        Task<List<Event>> GetUpcomingEventsAsync();
        Task<bool> UpdateBookingCountAsync(int eventId, int newCount);
    }
}
