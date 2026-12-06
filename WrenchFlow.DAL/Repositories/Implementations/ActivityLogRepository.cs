using Microsoft.EntityFrameworkCore;
using WrenchFlow.DAL.Data;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.DAL.Repositories.Implementations;

public class ActivityLogRepository : GenericRepository<ActivityLog>, IActivityLogRepository
{
    public ActivityLogRepository(AppDbContext context) : base(context) { }

    public async Task<List<ActivityLog>> GetFilteredAsync(
        int? userId, string? action, DateTime? from, DateTime? to, int take)
    {
        var query = _dbSet.Include(l => l.User).ThenInclude(u => u!.Person).AsQueryable();

        if (userId != null)
            query = query.Where(l => l.UserId == userId);
        if (!string.IsNullOrWhiteSpace(action))
            query = query.Where(l => l.Action.Contains(action));
        if (from != null)
            query = query.Where(l => l.LogDate >= from);
        if (to != null)
            query = query.Where(l => l.LogDate < to.Value.Date.AddDays(1));

        return await query.OrderByDescending(l => l.LogDate).Take(take).ToListAsync();
    }
}