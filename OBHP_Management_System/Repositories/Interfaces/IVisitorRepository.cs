using OBHP_Management_System.Models;

namespace OBHP_Management_System.Repositories.Interfaces
{
    public interface IVisitorRepository : IRepository<Visitor>
    {
        Task<Visitor?> ValidateLoginAsync(string email, string password);
        Task<Visitor?> GetByEmailAsync(string email);
    }
}
