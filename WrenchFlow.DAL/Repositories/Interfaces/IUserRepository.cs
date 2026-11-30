using WrenchFlow.DAL.Entities;

namespace WrenchFlow.DAL.Repositories.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByIdWithDetailsAsync(int id);
    Task<List<User>> GetAllWithDetailsAsync();
    Task<bool> UsernameExistsAsync(string username, int? excludeUserId = null);
    Task<User?> GetByUsernameWithDetailsAsync(string username);
}