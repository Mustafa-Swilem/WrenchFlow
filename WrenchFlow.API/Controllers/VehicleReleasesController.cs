using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WrenchFlow.API.Extensions;
using WrenchFlow.BLL.DTOs.Releases;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Controllers;

[Authorize(Roles = RoleNames.AdminOrReceptionist)]
[ApiController]
public class VehicleReleasesController : ControllerBase
{
    private readonly IReleaseService _service;

    public VehicleReleasesController(IReleaseService service) => _service = service;

    [HttpGet("api/vehicle-releases")]
    public async Task<ActionResult<List<ReleaseDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("api/vehicle-releases/{id:int}")]
    public async Task<ActionResult<ReleaseDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpGet("api/job-orders/{jobOrderId:int}/release")]
    public async Task<ActionResult<ReleaseDto>> GetByJobOrder(int jobOrderId)
        => Ok(await _service.GetByJobOrderAsync(jobOrderId));

    [HttpPost("api/job-orders/{jobOrderId:int}/release")]
    public async Task<ActionResult<ReleaseDto>> Create(int jobOrderId, CreateReleaseDto dto)
    {
        var isAdmin = User.IsInRole(RoleNames.Admin);
        var created = await _service.CreateAsync(jobOrderId, dto, User.GetUserId(), isAdmin);
        return CreatedAtAction(nameof(GetById), new { id = created.ReleaseId }, created);
    }
}