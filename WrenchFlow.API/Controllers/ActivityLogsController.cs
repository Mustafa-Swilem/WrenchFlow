using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WrenchFlow.BLL.DTOs.ActivityLogs;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Controllers;

[Authorize(Roles = RoleNames.Admin)]
[ApiController]
[Route("api/activity-logs")]
public class ActivityLogsController : ControllerBase
{
    private readonly IActivityLogService _service;

    public ActivityLogsController(IActivityLogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<ActivityLogDto>>> GetAll(
        [FromQuery] int? userId,
        [FromQuery] string? action,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int take = 100)
        => Ok(await _service.GetAllAsync(userId, action, from, to, take));
}