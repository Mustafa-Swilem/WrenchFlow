using WrenchFlow.DAL.Entities;

namespace WrenchFlow.DAL.Repositories.Interfaces;

public interface IActivityLogRepository : IGenericRepository<ActivityLog>
{
    Task<List<ActivityLog>> GetFilteredAsync(
        int? userId, string? action, DateTime? from, DateTime? to, int take);
}