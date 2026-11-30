using Microsoft.AspNetCore.Mvc;
using WrenchFlow.BLL.DTOs.Specializations;
using WrenchFlow.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using WrenchFlow.BLL.Enums;

namespace WrenchFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/specializations")]
public class SpecializationsController : ControllerBase
{
    private readonly ISpecializationService _service;

    public SpecializationsController(ISpecializationService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<SpecializationDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SpecializationDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public async Task<ActionResult<SpecializationDto>> Create(CreateSpecializationDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.SpecializationId }, created);
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<SpecializationDto>> Update(int id, UpdateSpecializationDto dto)
        => Ok(await _service.UpdateAsync(id, dto));
}