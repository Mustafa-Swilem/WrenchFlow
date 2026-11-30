using WrenchFlow.BLL.DTOs.Faults;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Exceptions;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class FaultService : IFaultService
{
    private static readonly string[] ActiveOrderStatuses =
    {
        nameof(JobOrderStatus.Open),
        nameof(JobOrderStatus.InProgress)
    };

    private static readonly Dictionary<FaultStatus, FaultStatus[]> AllowedTransitions = new()
    {
        [FaultStatus.Pending] = new[] { FaultStatus.InProgress, FaultStatus.Cancelled },
        [FaultStatus.InProgress] = new[] { FaultStatus.Completed, FaultStatus.Cancelled },
        [FaultStatus.Completed] = Array.Empty<FaultStatus>(),
        [FaultStatus.Cancelled] = Array.Empty<FaultStatus>()
    };

    private readonly IJobOrderFaultRepository _faults;
    private readonly IJobOrderRepository _orders;
    private readonly IGenericRepository<Specialization> _specializations;
    private readonly IJobOrderFaultAssignmentRepository _assignments;

    public FaultService(
        IJobOrderFaultRepository faults,
        IJobOrderRepository orders,
        IGenericRepository<Specialization> specializations,
        IJobOrderFaultAssignmentRepository assignments)
    {
        _faults = faults;
        _orders = orders;
        _specializations = specializations;
        _assignments = assignments;
    }

    public async Task<List<FaultDto>> GetByJobOrderAsync(int jobOrderId)
    {
        _ = await _orders.GetByIdAsync(jobOrderId)
            ?? throw new NotFoundException($"Job order {jobOrderId} not found.");

        var list = await _faults.GetByJobOrderIdAsync(jobOrderId);
        return list.Select(f => f.ToDto()).ToList();
    }

    public async Task<FaultDto> GetByIdAsync(int id)
    {
        var fault = await _faults.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Fault {id} not found.");
        return fault.ToDto();
    }

    public async Task<FaultDto> CreateAsync(int jobOrderId, CreateFaultDto dto)
    {
        var order = await _orders.GetByIdAsync(jobOrderId)
            ?? throw new NotFoundException($"Job order {jobOrderId} not found.");

        EnsureOrderIsActive(order.OrderStatus);
        var specialization = await GetSpecializationAsync(dto.RequiredSpecializationId);

        var fault = new JobOrderFault
        {
            JobOrderId = jobOrderId,
            FaultDescription = dto.FaultDescription.Trim(),
            Severity = dto.Severity!.Value.ToString(),
            RequiredSpecialization = specialization,
            LaborCost = dto.LaborCost,
            ApprovalStatus = (int)FaultApprovalStatus.Pending,
            FaultStatus = nameof(FaultStatus.Pending)
        };

        await _faults.AddAsync(fault);
        await _faults.SaveChangesAsync();

        return fault.ToDto();
    }

    public async Task<FaultDto> UpdateAsync(int id, UpdateFaultDto dto)
    {
        var fault = await _faults.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Fault {id} not found.");

        if (fault.ApprovalStatus != (int)FaultApprovalStatus.Pending
            || fault.FaultStatus != nameof(FaultStatus.Pending))
            throw new BusinessRuleException(
                "Only faults awaiting the customer's decision can be edited.");

        EnsureOrderIsActive(fault.JobOrder.OrderStatus);
        var specialization = await GetSpecializationAsync(dto.RequiredSpecializationId);

        fault.FaultDescription = dto.FaultDescription.Trim();
        fault.Severity = dto.Severity!.Value.ToString();
        fault.RequiredSpecialization = specialization;
        fault.LaborCost = dto.LaborCost;

        await _faults.SaveChangesAsync();
        return fault.ToDto();
    }

    public async Task<FaultDto> DecideAsync(int id, DecideFaultDto dto)
    {
        var decision = dto.Decision!.Value;
        if (decision == FaultApprovalStatus.Pending)
            throw new BusinessRuleException("The decision must be Approved or Rejected.");

        var fault = await _faults.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Fault {id} not found.");

        if (fault.ApprovalStatus != (int)FaultApprovalStatus.Pending)
            throw new BusinessRuleException("A decision was already recorded for this fault.");

        if (fault.FaultStatus == nameof(FaultStatus.Cancelled))
            throw new BusinessRuleException("This fault is cancelled.");

        EnsureOrderIsActive(fault.JobOrder.OrderStatus);

        fault.ApprovalStatus = (int)decision;
        fault.DecisionDate = DateTime.Now;

        if (decision == FaultApprovalStatus.Rejected)
            fault.FaultStatus = nameof(FaultStatus.Cancelled);

        await _faults.SaveChangesAsync();
        return fault.ToDto();
    }

    public async Task<FaultDto> ChangeStatusAsync(int id, ChangeFaultStatusDto dto)
    {
        var fault = await _faults.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Fault {id} not found.");

        var current = Enum.Parse<FaultStatus>(fault.FaultStatus);
        var target = dto.Status!.Value;

        if (current == target)
            throw new BusinessRuleException($"The fault is already {current}.");

        if (target != FaultStatus.Cancelled)
            throw new BusinessRuleException(
                "Fault progress follows technician assignments. Only cancelling is done manually.");

        if (!AllowedTransitions[current].Contains(target))
            throw new BusinessRuleException($"Cannot change the status from {current} to {target}.");

        EnsureOrderIsActive(fault.JobOrder.OrderStatus);

        foreach (var assignment in await _assignments.GetActiveByFaultIdAsync(id))
            assignment.AssignmentStatus = nameof(AssignmentStatus.Cancelled);

        fault.FaultStatus = nameof(FaultStatus.Cancelled);
        await _faults.SaveChangesAsync();

        return fault.ToDto();
    }
    private static void EnsureOrderIsActive(string orderStatus)
    {
        if (!ActiveOrderStatuses.Contains(orderStatus))
            throw new BusinessRuleException("The job order is closed.");
    }

    private async Task<Specialization> GetSpecializationAsync(int id)
        => await _specializations.GetByIdAsync(id)
            ?? throw new NotFoundException($"Specialization {id} not found.");
}