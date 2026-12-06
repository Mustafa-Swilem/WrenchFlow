using WrenchFlow.BLL.DTOs.ActivityLogs;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class ActivityLogMappings
{
    public static ActivityLogDto ToDto(this ActivityLog log) => new()
    {
        LogId = log.LogId,
        UserId = log.UserId,
        UserName = log.User == null
            ? "System"
            : $"{log.User.Person.FirstName} {log.User.Person.LastName}",
        Action = log.Action,
        LogDetails = log.LogDetails,
        LogDate = log.LogDate
    };
}