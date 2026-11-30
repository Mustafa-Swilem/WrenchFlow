using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WrenchFlow.BLL.DTOs.Faults;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Controllers;

[Authorize(Roles = RoleNames.AllStaff)]
[ApiController]
public class JobOrderFaultsController : ControllerBase
{
    private readonly IFaultService _service;

    public JobOrderFaultsController(IFaultService service) => _service = service;

    [HttpGet("api/job-orders/{jobOrderId:int}/faults")]
    public async Task<ActionResult<List<FaultDto>>> GetByJobOrder(int jobOrderId)
        => Ok(await _service.GetByJobOrderAsync(jobOrderId));

    [HttpPost("api/job-orders/{jobOrderId:int}/faults")]
    public async Task<ActionResult<FaultDto>> Create(int jobOrderId, CreateFaultDto dto)
    {
        var created = await _service.CreateAsync(jobOrderId, dto);
        return CreatedAtAction(nameof(GetById), new { id = created.JobOrderFaultId }, created);
    }

    [HttpGet("api/faults/{id:int}")]
    public async Task<ActionResult<FaultDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPut("api/faults/{id:int}")]
    public async Task<ActionResult<FaultDto>> Update(int id, UpdateFaultDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    [Authorize(Roles = RoleNames.AdminOrReceptionist)]
    [HttpPost("api/faults/{id:int}/decision")]
    public async Task<ActionResult<FaultDto>> Decide(int id, DecideFaultDto dto)
        => Ok(await _service.DecideAsync(id, dto));

    [Authorize(Roles = RoleNames.AdminOrReceptionist)]
    [HttpPost("api/faults/{id:int}/status")]
    public async Task<ActionResult<FaultDto>> ChangeStatus(int id, ChangeFaultStatusDto dto)
        => Ok(await _service.ChangeStatusAsync(id, dto));
}