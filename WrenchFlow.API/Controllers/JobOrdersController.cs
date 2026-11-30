using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WrenchFlow.API.Extensions;
using WrenchFlow.BLL.DTOs.JobOrders;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Controllers;

[Authorize(Roles = RoleNames.AdminOrReceptionist)]
[ApiController]
[Route("api/job-orders")]
public class JobOrdersController : ControllerBase
{
    private readonly IJobOrderService _service;

    public JobOrdersController(IJobOrderService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<JobOrderDto>>> GetAll(
        [FromQuery] JobOrderStatus? status,
        [FromQuery] int? vehicleId,
        [FromQuery] int? customerId)
        => Ok(await _service.GetAllAsync(status, vehicleId, customerId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<JobOrderDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<JobOrderDto>> Create(CreateJobOrderDto dto)
    {
        var created = await _service.CreateAsync(dto, User.GetUserId());
        return CreatedAtAction(nameof(GetById), new { id = created.JobOrderId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<JobOrderDto>> Update(int id, UpdateJobOrderDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    [HttpPost("{id:int}/status")]
    public async Task<ActionResult<JobOrderDto>> ChangeStatus(int id, ChangeJobOrderStatusDto dto)
        => Ok(await _service.ChangeStatusAsync(id, dto));
}