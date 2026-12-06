using WrenchFlow.BLL.DTOs.Releases;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Exceptions;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class ReleaseService : IReleaseService
{
    private readonly IVehicleReleaseRepository _releases;
    private readonly IJobOrderRepository _orders;
    private readonly IInvoiceRepository _invoices;

    public ReleaseService(
        IVehicleReleaseRepository releases,
        IJobOrderRepository orders,
        IInvoiceRepository invoices)
    {
        _releases = releases;
        _orders = orders;
        _invoices = invoices;
    }

    public async Task<List<ReleaseDto>> GetAllAsync()
    {
        var list = await _releases.GetAllWithDetailsAsync();
        return list.Select(r => r.ToDto()).ToList();
    }

    public async Task<ReleaseDto> GetByIdAsync(int id)
    {
        var release = await _releases.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Release {id} not found.");
        return release.ToDto();
    }

    public async Task<ReleaseDto> GetByJobOrderAsync(int jobOrderId)
    {
        var release = await _releases.GetByJobOrderIdWithDetailsAsync(jobOrderId)
            ?? throw new NotFoundException($"No release for job order {jobOrderId}.");
        return release.ToDto();
    }

    public async Task<ReleaseDto> CreateAsync(
        int jobOrderId, CreateReleaseDto dto, int releasedByUserId, bool isAdmin)
    {
        var order = await _orders.GetByIdAsync(jobOrderId)
            ?? throw new NotFoundException($"Job order {jobOrderId} not found.");

        if (order.OrderStatus != nameof(JobOrderStatus.Completed))
            throw new BusinessRuleException("Only a completed job order can be released.");

        if (await _releases.ExistsForJobOrderAsync(jobOrderId))
            throw new BusinessRuleException("This vehicle has already been released.");

        var invoice = await _invoices.GetByJobOrderIdWithDetailsAsync(jobOrderId)
            ?? throw new BusinessRuleException("Issue an invoice before releasing the vehicle.");

        var fullyPaid = invoice.InvoiceStatus == nameof(InvoiceStatus.Paid);
        string? reason = null;

        if (!fullyPaid)
        {
            if (!isAdmin)
                throw new BusinessRuleException(
                    "The invoice is not fully paid. Only an admin can approve the release.");

            reason = dto.AdminApprovalReason?.Trim();
            if (string.IsNullOrEmpty(reason))
                throw new BusinessRuleException(
                    "A reason is required to release a vehicle with an unpaid balance.");
        }

        var release = new VehicleRelease
        {
            JobOrderId = jobOrderId,
            ReleasedByUserId = releasedByUserId,
            ReceivedByName = dto.ReceivedByName.Trim(),
            HasAdminApproval = !fullyPaid,
            AdminApprovalReason = reason
        };

        await _releases.AddAsync(release);
        await _releases.SaveChangesAsync();

        var saved = await _releases.GetByIdWithDetailsAsync(release.ReleaseId);
        return saved!.ToDto();
    }
}