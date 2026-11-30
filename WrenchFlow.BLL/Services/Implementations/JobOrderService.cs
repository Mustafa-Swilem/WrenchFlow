using WrenchFlow.BLL.DTOs.JobOrders;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Exceptions;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class JobOrderService : IJobOrderService
{
    private static readonly string[] ActiveStatuses =
    {
        nameof(JobOrderStatus.Open),
        nameof(JobOrderStatus.InProgress)
    };

    private static readonly Dictionary<JobOrderStatus, JobOrderStatus[]> AllowedTransitions = new()
    {
        [JobOrderStatus.Open] = new[] { JobOrderStatus.InProgress, JobOrderStatus.Cancelled },
        [JobOrderStatus.InProgress] = new[] { JobOrderStatus.Completed, JobOrderStatus.Cancelled },
        [JobOrderStatus.Completed] = Array.Empty<JobOrderStatus>(),
        [JobOrderStatus.Cancelled] = Array.Empty<JobOrderStatus>()
    };

    private readonly IJobOrderRepository _orders;
    private readonly IVehicleRepository _vehicles;
    private readonly IJobOrderFaultRepository _faults;
    private readonly IJobOrderFaultAssignmentRepository _assignments;

    public JobOrderService(
        IJobOrderRepository orders,
        IVehicleRepository vehicles,
        IJobOrderFaultRepository faults,
        IJobOrderFaultAssignmentRepository assignments)
    {
        _orders = orders;
        _vehicles = vehicles;
        _faults = faults;
        _assignments = assignments;
    }

    public async Task<List<JobOrderDto>> GetAllAsync(
        JobOrderStatus? status, int? vehicleId, int? customerId)
    {
        var list = await _orders.GetFilteredWithDetailsAsync(
            status?.ToString(), vehicleId, customerId);
        return list.Select(o => o.ToDto()).ToList();
    }

    public async Task<JobOrderDto> GetByIdAsync(int id)
    {
        var order = await _orders.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Job order {id} not found.");
        return order.ToDto();
    }

    public async Task<JobOrderDto> CreateAsync(CreateJobOrderDto dto, int receivedByUserId)
    {
        var vehicle = await _vehicles.GetByIdWithOwnerAsync(dto.VehicleId)
            ?? throw new NotFoundException($"Vehicle {dto.VehicleId} not found.");

        if (!vehicle.Customer.IsActive)
            throw new BusinessRuleException("The owner of this vehicle is not an active customer.");

        if (await _orders.VehicleHasOrderWithStatusAsync(dto.VehicleId, ActiveStatuses))
            throw new BusinessRuleException("This vehicle already has an open job order.");

        var order = new JobOrder
        {
            VehicleId = dto.VehicleId,
            ReceivedByUserId = receivedByUserId,
            InitialComplaint = dto.InitialComplaint.Trim(),
            OrderStatus = nameof(JobOrderStatus.Open)
        };

        await _orders.AddAsync(order);
        await _orders.SaveChangesAsync();

        var saved = await _orders.GetByIdWithDetailsAsync(order.JobOrderId);
        return saved!.ToDto();
    }

    public async Task<JobOrderDto> UpdateAsync(int id, UpdateJobOrderDto dto)
    {
        var order = await _orders.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Job order {id} not found.");

        if (order.OrderStatus != nameof(JobOrderStatus.Open))
            throw new BusinessRuleException("The complaint can only be edited while the order is Open.");

        order.InitialComplaint = dto.InitialComplaint.Trim();
        await _orders.SaveChangesAsync();

        return order.ToDto();
    }

    public async Task<JobOrderDto> ChangeStatusAsync(int id, ChangeJobOrderStatusDto dto)
    {
        var order = await _orders.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Job order {id} not found.");

        var current = Enum.Parse<JobOrderStatus>(order.OrderStatus);
        var target = dto.Status!.Value;

        if (current == target)
            throw new BusinessRuleException($"The order is already {current}.");

        if (!AllowedTransitions[current].Contains(target))
            throw new BusinessRuleException($"Cannot change the status from {current} to {target}.");

        if (target == JobOrderStatus.Completed)
        {
            if (await _faults.HasOpenFaultsAsync(id))
                throw new BusinessRuleException(
                    "The order still has faults that are not completed or cancelled.");

            order.CompletionDate = DateTime.Now;
        }

        if (target == JobOrderStatus.Cancelled)
        {
            foreach (var fault in await _faults.GetOpenFaultsAsync(id))
                fault.FaultStatus = nameof(FaultStatus.Cancelled);

            foreach (var assignment in await _assignments.GetActiveByJobOrderIdAsync(id))
                assignment.AssignmentStatus = nameof(AssignmentStatus.Cancelled);
        }

        order.OrderStatus = target.ToString();
        await _orders.SaveChangesAsync();

        return order.ToDto();
    }
}