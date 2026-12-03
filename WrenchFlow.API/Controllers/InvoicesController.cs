using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WrenchFlow.BLL.DTOs.Invoices;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Controllers;

[Authorize(Roles = RoleNames.AdminOrReceptionist)]
[ApiController]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _service;

    public InvoicesController(IInvoiceService service) => _service = service;

    [HttpGet("api/invoices")]
    public async Task<ActionResult<List<InvoiceDto>>> GetAll([FromQuery] InvoiceStatus? status)
        => Ok(await _service.GetAllAsync(status));

    [HttpGet("api/invoices/{id:int}")]
    public async Task<ActionResult<InvoiceDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpGet("api/job-orders/{jobOrderId:int}/invoice")]
    public async Task<ActionResult<InvoiceDto>> GetByJobOrder(int jobOrderId)
        => Ok(await _service.GetByJobOrderAsync(jobOrderId));

    [HttpPost("api/job-orders/{jobOrderId:int}/invoice")]
    public async Task<ActionResult<InvoiceDto>> Create(int jobOrderId, CreateInvoiceDto dto)
    {
        var created = await _service.CreateAsync(jobOrderId, dto);
        return CreatedAtAction(nameof(GetById), new { id = created.InvoiceId }, created);
    }
}