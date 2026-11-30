using WrenchFlow.BLL.DTOs.Assignments;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Exceptions;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class AssignmentService : IAssignmentService
{
    private readonly IJobOrderFaultAssignmentRepository _assignments;
    private readonly IJobOrderFaultRepository _faults;

    public AssignmentService(
        IJobOrderFaultAssignmentRepository assignments,
        IJobOrderFaultRepository faults)
    {
        _assignments = assignments;
        _faults = faults;
    }

    public async Task<List<AssignmentDto>> GetByFaultAsync(int faultId)
    {
        _ = await _faults.GetByIdAsync(faultId)
            ?? throw new NotFoundException($"Fault {faultId} not found.");

        var list = await _assignments.GetByFaultIdWithDetailsAsync(faultId);
        return list.Select(a => a.ToDto()).ToList();
    }

    public async Task<List<AssignmentDto>> GetMyAsync(int userId, AssignmentStatus? status)
    {
        var list = await _assignments.GetByTechnicianAsync(userId, status?.ToString());
        return list.Select(a => a.ToDto()).ToList();
    }

    public async Task<AssignmentDto> GetByIdAsync(int id, int? restrictToUserId)
    {
        var assignment = await _assignments.GetByIdWithDetailsAsync(id);

        if (assignment == null
            || (restrictToUserId != null && assignment.AssignedUserId != restrictToUserId))
            throw new NotFoundException($"Assignment {id} not found.");

        return assignment.ToDto();
    }

    public async Task<AssignmentDto> CreateAsync(
        int faultId, CreateAssignmentDto dto, int assignedByUserId)
    {
        var fault = await _faults.GetByIdWithDetailsAsync(faultId)
            ?? throw new NotFoundException($"Fault {faultId} not found.");

        if (fault.ApprovalStatus != (int)FaultApprovalStatus.Approved)
            throw new BusinessRuleException("Only approved faults can be assigned.");

        if (fault.FaultStatus != nameof(FaultStatus.Pending)
            && fault.FaultStatus != nameof(FaultStatus.InProgress))
            throw new BusinessRuleException("This fault is already closed.");

        if (fault.JobOrder.OrderStatus != nameof(JobOrderStatus.InProgress))
            throw new BusinessRuleException("Start the job order before assigning its faults.");

        if (!await _assignments.UserIsActiveAsync(dto.AssignedUserId))
            throw new NotFoundException($"Active user {dto.AssignedUserId} not found.");

        if (!await _assignments.UserHasSpecializationAsync(
                dto.AssignedUserId, fault.RequiredSpecializationId))
            throw new BusinessRuleException(
                "The technician does not have the specialization required for this fault.");

        if (await _assignments.TechnicianHasActiveAssignmentAsync(faultId, dto.AssignedUserId))
            throw new BusinessRuleException("This technician is already working on this fault.");

        var assignment = new JobOrderFaultAssignment
        {
            JobOrderFaultId = faultId,
            AssignedUserId = dto.AssignedUserId,
            AssignedByUserId = assignedByUserId,
            TaskType = dto.TaskType.Trim(),
            AssignmentStatus = nameof(AssignmentStatus.InProgress)
        };

        await _assignments.AddAsync(assignment);

        fault.FaultStatus = nameof(FaultStatus.InProgress);

        await _assignments.SaveChangesAsync();

        var saved = await _assignments.GetByIdWithDetailsAsync(assignment.AssignmentId);
        return saved!.ToDto();
    }

    public async Task<AssignmentDto> CompleteAsync(int id, int currentUserId)
    {
        var assignment = await _assignments.GetByIdWithDetailsAsync(id);

        if (assignment == null || assignment.AssignedUserId != currentUserId)
            throw new NotFoundException($"Assignment {id} not found.");

        EnsureInProgress(assignment);

        assignment.AssignmentStatus = nameof(AssignmentStatus.Completed);
        await SyncFaultStatusAsync(assignment.JobOrderFault);
        await _assignments.SaveChangesAsync();

        return assignment.ToDto();
    }

    public async Task<AssignmentDto> CancelAsync(int id)
    {
        var assignment = await _assignments.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Assignment {id} not found.");

        EnsureInProgress(assignment);

        assignment.AssignmentStatus = nameof(AssignmentStatus.Cancelled);
        await SyncFaultStatusAsync(assignment.JobOrderFault);
        await _assignments.SaveChangesAsync();

        return assignment.ToDto();
    }

    private static void EnsureInProgress(JobOrderFaultAssignment assignment)
    {
        if (assignment.AssignmentStatus != nameof(AssignmentStatus.InProgress))
            throw new BusinessRuleException(
                $"The assignment is already {assignment.AssignmentStatus}.");
    }

    private async Task SyncFaultStatusAsync(JobOrderFault fault)
    {
        if (fault.FaultStatus == nameof(FaultStatus.Cancelled)
            || fault.FaultStatus == nameof(FaultStatus.Completed))
            return;

        var all = await _assignments.GetAllByFaultIdAsync(fault.JobOrderFaultId);

        if (all.Any(a => a.AssignmentStatus == nameof(AssignmentStatus.InProgress)))
            fault.FaultStatus = nameof(FaultStatus.InProgress);
        else if (all.Any(a => a.AssignmentStatus == nameof(AssignmentStatus.Completed)))
            fault.FaultStatus = nameof(FaultStatus.Completed);
        else
            fault.FaultStatus = nameof(FaultStatus.Pending);
    }
}