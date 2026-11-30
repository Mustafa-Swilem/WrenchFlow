using Microsoft.EntityFrameworkCore;
using WrenchFlow.DAL.Data;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.DAL.Repositories.Implementations;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    private IQueryable<User> WithDetails()
        => _dbSet.Include(u => u.Person)
                 .Include(u => u.UserSpecializations)
                    .ThenInclude(us => us.Specialization);

    public async Task<User?> GetByIdWithDetailsAsync(int id)
        => await WithDetails().FirstOrDefaultAsync(u => u.UserId == id);

    public async Task<List<User>> GetAllWithDetailsAsync()
        => await WithDetails().ToListAsync();

    public async Task<bool> UsernameExistsAsync(string username, int? excludeUserId = null)
        => await _dbSet.AnyAsync(u => u.Username == username
            && (excludeUserId == null || u.UserId != excludeUserId));
    public async Task<User?> GetByUsernameWithDetailsAsync(string username)
    => await WithDetails().FirstOrDefaultAsync(u => u.Username == username);
}