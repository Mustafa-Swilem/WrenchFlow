using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WrenchFlow.BLL.DTOs.Payments;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Controllers;

[Authorize(Roles = RoleNames.AdminOrReceptionist)]
[ApiController]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service) => _service = service;

    [HttpGet("api/invoices/{invoiceId:int}/payments")]
    public async Task<ActionResult<List<PaymentDto>>> GetByInvoice(int invoiceId)
        => Ok(await _service.GetByInvoiceAsync(invoiceId));

    [HttpPost("api/invoices/{invoiceId:int}/payments")]
    public async Task<ActionResult<PaymentDto>> Create(int invoiceId, CreatePaymentDto dto)
    {
        var created = await _service.CreateAsync(invoiceId, dto);
        return CreatedAtAction(nameof(GetById), new { id = created.PaymentId }, created);
    }

    [HttpGet("api/payments/{id:int}")]
    public async Task<ActionResult<PaymentDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));
}