using WrenchFlow.BLL.DTOs.ActivityLogs;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class ActivityLogService : IActivityLogService
{
    private readonly IActivityLogRepository _logs;

    public ActivityLogService(IActivityLogRepository logs) => _logs = logs;

    public async Task<List<ActivityLogDto>> GetAllAsync(
        int? userId, string? action, DateTime? from, DateTime? to, int take)
    {
        take = Math.Clamp(take, 1, 500);
        var list = await _logs.GetFilteredAsync(userId, action, from, to, take);
        return list.Select(l => l.ToDto()).ToList();
    }

    public async Task LogAsync(int? userId, string action, string? details)
    {
        await _logs.AddAsync(new ActivityLog
        {
            UserId = userId,
            Action = action.Length <= 50 ? action : action[..50],
            LogDetails = details
        });
        await _logs.SaveChangesAsync();
    }
}