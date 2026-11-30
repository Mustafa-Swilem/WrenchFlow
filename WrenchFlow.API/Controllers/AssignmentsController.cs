using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WrenchFlow.API.Extensions;
using WrenchFlow.BLL.DTOs.Assignments;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Controllers;

[Authorize(Roles = RoleNames.AllStaff)]
[ApiController]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _service;

    public AssignmentsController(IAssignmentService service) => _service = service;

    [Authorize(Roles = RoleNames.AdminOrReceptionist)]
    [HttpGet("api/faults/{faultId:int}/assignments")]
    public async Task<ActionResult<List<AssignmentDto>>> GetByFault(int faultId)
        => Ok(await _service.GetByFaultAsync(faultId));

    [Authorize(Roles = RoleNames.AdminOrReceptionist)]
    [HttpPost("api/faults/{faultId:int}/assignments")]
    public async Task<ActionResult<AssignmentDto>> Create(int faultId, CreateAssignmentDto dto)
    {
        var created = await _service.CreateAsync(faultId, dto, User.GetUserId());
        return CreatedAtAction(nameof(GetById), new { id = created.AssignmentId }, created);
    }

    [HttpGet("api/assignments/{id:int}")]
    public async Task<ActionResult<AssignmentDto>> GetById(int id)
    {
        int? restrictTo = User.IsInRole(RoleNames.Technician) ? User.GetUserId() : null;
        return Ok(await _service.GetByIdAsync(id, restrictTo));
    }

    [Authorize(Roles = RoleNames.Technician)]
    [HttpGet("api/my-assignments")]
    public async Task<ActionResult<List<AssignmentDto>>> GetMine([FromQuery] AssignmentStatus? status)
        => Ok(await _service.GetMyAsync(User.GetUserId(), status));

    [Authorize(Roles = RoleNames.Technician)]
    [HttpPost("api/assignments/{id:int}/complete")]
    public async Task<ActionResult<AssignmentDto>> Complete(int id)
        => Ok(await _service.CompleteAsync(id, User.GetUserId()));

    [Authorize(Roles = RoleNames.AdminOrReceptionist)]
    [HttpPost("api/assignments/{id:int}/cancel")]
    public async Task<ActionResult<AssignmentDto>> Cancel(int id)
        => Ok(await _service.CancelAsync(id));
}