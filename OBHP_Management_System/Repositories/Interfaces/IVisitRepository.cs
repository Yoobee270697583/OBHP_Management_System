using OBHP_Management_System.Models;

namespace OBHP_Management_System.Repositories.Interfaces
{
    public interface IVisitRepository : IRepository<Visit>
    {
        Task<List<Visit>> GetVisitsByVisitorIdAsync(int visitorId);
    }
}
