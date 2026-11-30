using WrenchFlow.BLL.DTOs.SpareParts;
using WrenchFlow.BLL.Exceptions;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class SparePartService : ISparePartService
{
    private readonly IGenericRepository<SparePart> _repo;

    public SparePartService(IGenericRepository<SparePart> repo) => _repo = repo;

    public async Task<List<SparePartDto>> GetAllAsync(string? search)
    {
        List<SparePart> list;

        if (string.IsNullOrWhiteSpace(search))
        {
            list = await _repo.GetAllAsync();
        }
        else
        {
            var term = search.Trim();
            list = await _repo.FindAsync(p => p.PartCode.Contains(term) || p.PartName.Contains(term));
        }

        return list.OrderBy(p => p.PartName).Select(p => p.ToDto()).ToList();
    }

    public async Task<SparePartDto> GetByIdAsync(int id)
    {
        var part = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Spare part {id} not found.");
        return part.ToDto();
    }

    public async Task<SparePartDto> CreateAsync(CreateSparePartDto dto)
    {
        var code = dto.PartCode.Trim();

        var duplicates = await _repo.FindAsync(p => p.PartCode == code);
        if (duplicates.Any())
            throw new BusinessRuleException("A spare part with this code already exists.");

        var part = dto.ToEntity();
        await _repo.AddAsync(part);
        await _repo.SaveChangesAsync();

        return part.ToDto();
    }

    public async Task<SparePartDto> UpdateAsync(int id, UpdateSparePartDto dto)
    {
        var part = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Spare part {id} not found.");

        var code = dto.PartCode.Trim();

        var duplicates = await _repo.FindAsync(p => p.PartCode == code && p.SparePartId != id);
        if (duplicates.Any())
            throw new BusinessRuleException("A spare part with this code already exists.");

        dto.ApplyTo(part);
        await _repo.SaveChangesAsync();

        return part.ToDto();
    }

    public async Task<SparePartDto> AdjustStockAsync(int id, AdjustStockDto dto)
    {
        if (dto.QuantityChange == 0)
            throw new BusinessRuleException("Quantity change cannot be zero.");

        var part = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException($"Spare part {id} not found.");

        var newQuantity = part.QuantityInStock + dto.QuantityChange;
        if (newQuantity < 0)
            throw new BusinessRuleException(
                $"Insufficient stock. Available: {part.QuantityInStock}.");

        part.QuantityInStock = newQuantity;
        await _repo.SaveChangesAsync();

        return part.ToDto();
    }
}