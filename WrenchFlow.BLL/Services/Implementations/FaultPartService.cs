using WrenchFlow.BLL.DTOs.FaultParts;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Exceptions;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class FaultPartService : IFaultPartService
{
    private readonly IJobOrderFaultSparePartRepository _faultParts;
    private readonly IJobOrderFaultRepository _faults;
    private readonly IGenericRepository<SparePart> _parts;

    public FaultPartService(
        IJobOrderFaultSparePartRepository faultParts,
        IJobOrderFaultRepository faults,
        IGenericRepository<SparePart> parts)
    {
        _faultParts = faultParts;
        _faults = faults;
        _parts = parts;
    }

    public async Task<List<FaultPartDto>> GetByFaultAsync(int faultId)
    {
        _ = await _faults.GetByIdAsync(faultId)
            ?? throw new NotFoundException($"Fault {faultId} not found.");

        var list = await _faultParts.GetByFaultIdAsync(faultId);
        return list.Select(p => p.ToDto()).ToList();
    }

    public async Task<FaultPartDto> CreateAsync(int faultId, CreateFaultPartDto dto)
    {
        var fault = await _faults.GetByIdWithDetailsAsync(faultId)
            ?? throw new NotFoundException($"Fault {faultId} not found.");

        EnsureCanModifyParts(fault);

        var part = await _parts.GetByIdAsync(dto.SparePartId)
            ?? throw new NotFoundException($"Spare part {dto.SparePartId} not found.");

        if (dto.Quantity > part.QuantityInStock)
            throw new BusinessRuleException(
                $"Not enough stock. Available: {part.QuantityInStock}.");

        part.QuantityInStock -= dto.Quantity;

        var line = new JobOrderFaultSparePart
        {
            JobOrderFaultId = faultId,
            SparePartId = part.SparePartId,
            Quantity = dto.Quantity,
            UnitPrice = part.SellingPrice,
            TotalPrice = part.SellingPrice * dto.Quantity,
            WarrantyMonths = dto.WarrantyMonths ?? part.DefaultWarrantyMonths
        };

        await _faultParts.AddAsync(line);
        await _faultParts.SaveChangesAsync();

        var saved = await _faultParts.GetByIdWithDetailsAsync(line.FaultPartId);
        return saved!.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var line = await _faultParts.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Fault part {id} not found.");

        EnsureCanModifyParts(line.JobOrderFault);

        line.SparePart.QuantityInStock += line.Quantity;
        _faultParts.Remove(line);
        await _faultParts.SaveChangesAsync();
    }

    private static void EnsureCanModifyParts(JobOrderFault fault)
    {
        if (fault.FaultStatus != nameof(FaultStatus.InProgress))
            throw new BusinessRuleException(
                "Parts can only be changed while the fault is InProgress.");

        if (fault.JobOrder.OrderStatus != nameof(JobOrderStatus.InProgress))
            throw new BusinessRuleException("The job order is not in progress.");
    }
}