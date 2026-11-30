using Microsoft.EntityFrameworkCore;
using WrenchFlow.DAL.Data;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.DAL.Repositories.Implementations;

public class JobOrderRepository : GenericRepository<JobOrder>, IJobOrderRepository
{
    public JobOrderRepository(AppDbContext context) : base(context) { }

    private IQueryable<JobOrder> WithDetails()
        => _dbSet
            .Include(o => o.Vehicle).ThenInclude(v => v.Customer).ThenInclude(c => c.Person)
            .Include(o => o.ReceivedByUser).ThenInclude(u => u.Person);

    public async Task<JobOrder?> GetByIdWithDetailsAsync(int id)
        => await WithDetails().FirstOrDefaultAsync(o => o.JobOrderId == id);

    public async Task<List<JobOrder>> GetFilteredWithDetailsAsync(
        string? status, int? vehicleId, int? customerId)
    {
        var query = WithDetails();

        if (status != null)
            query = query.Where(o => o.OrderStatus == status);
        if (vehicleId != null)
            query = query.Where(o => o.VehicleId == vehicleId);
        if (customerId != null)
            query = query.Where(o => o.Vehicle.CustomerId == customerId);

        return await query.OrderByDescending(o => o.CreatedDate).ToListAsync();
    }

    public async Task<bool> VehicleHasOrderWithStatusAsync(int vehicleId, string[] statuses)
        => await _dbSet.AnyAsync(o => o.VehicleId == vehicleId && statuses.Contains(o.OrderStatus));
}