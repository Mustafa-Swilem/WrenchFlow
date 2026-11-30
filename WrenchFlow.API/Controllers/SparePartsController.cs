using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WrenchFlow.BLL.DTOs.SpareParts;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/spare-parts")]
public class SparePartsController : ControllerBase
{
    private readonly ISparePartService _service;

    public SparePartsController(ISparePartService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<SparePartDto>>> GetAll([FromQuery] string? search)
        => Ok(await _service.GetAllAsync(search));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SparePartDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public async Task<ActionResult<SparePartDto>> Create(CreateSparePartDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.SparePartId }, created);
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<SparePartDto>> Update(int id, UpdateSparePartDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost("{id:int}/stock")]
    public async Task<ActionResult<SparePartDto>> AdjustStock(int id, AdjustStockDto dto)
        => Ok(await _service.AdjustStockAsync(id, dto));
}