using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WrenchFlow.BLL.DTOs.FaultParts;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Controllers;

[Authorize(Roles = RoleNames.AllStaff)]
[ApiController]
public class FaultPartsController : ControllerBase
{
    private readonly IFaultPartService _service;

    public FaultPartsController(IFaultPartService service) => _service = service;

    [HttpGet("api/faults/{faultId:int}/parts")]
    public async Task<ActionResult<List<FaultPartDto>>> GetByFault(int faultId)
        => Ok(await _service.GetByFaultAsync(faultId));

    [HttpPost("api/faults/{faultId:int}/parts")]
    public async Task<ActionResult<FaultPartDto>> Create(int faultId, CreateFaultPartDto dto)
    {
        var created = await _service.CreateAsync(faultId, dto);
        return CreatedAtAction(nameof(GetByFault), new { faultId }, created);
    }

    [HttpDelete("api/fault-parts/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}