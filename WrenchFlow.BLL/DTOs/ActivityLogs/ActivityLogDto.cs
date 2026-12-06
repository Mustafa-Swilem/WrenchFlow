namespace WrenchFlow.BLL.DTOs.ActivityLogs;

public class ActivityLogDto
{
    public int LogId { get; set; }
    public int? UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? LogDetails { get; set; }
    public DateTime LogDate { get; set; }
}