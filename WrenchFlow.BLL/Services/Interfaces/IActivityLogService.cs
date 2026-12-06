using WrenchFlow.BLL.DTOs.ActivityLogs;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface IActivityLogService
{
    Task<List<ActivityLogDto>> GetAllAsync(
        int? userId, string? action, DateTime? from, DateTime? to, int take);
    Task LogAsync(int? userId, string action, string? details);
}