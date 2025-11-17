using OBHP_Management_System.Models;
using System.Threading.Tasks;

namespace OBHP_Management_System.Repositories.Interfaces
{
    public interface IAdminRepository : IRepository<Admin>
    {
        Task<Admin?> ValidateLoginAsync(string username, string password);
        Task UpdateLastLoginAsync(int adminId);
    }
}