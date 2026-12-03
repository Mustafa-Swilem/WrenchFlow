using Microsoft.EntityFrameworkCore;
using WrenchFlow.DAL.Data;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.DAL.Repositories.Implementations;

public class JobOrderFaultSparePartRepository
    : GenericRepository<JobOrderFaultSparePart>, IJobOrderFaultSparePartRepository
{
    public JobOrderFaultSparePartRepository(AppDbContext context) : base(context) { }

    private IQueryable<JobOrderFaultSparePart> WithDetails()
        => _dbSet
            .Include(p => p.SparePart)
            .Include(p => p.JobOrderFault).ThenInclude(f => f.JobOrder);

    public async Task<JobOrderFaultSparePart?> GetByIdWithDetailsAsync(int id)
        => await WithDetails().FirstOrDefaultAsync(p => p.FaultPartId == id);

    public async Task<List<JobOrderFaultSparePart>> GetByFaultIdAsync(int faultId)
        => await WithDetails()
            .Where(p => p.JobOrderFaultId == faultId)
            .OrderBy(p => p.FaultPartId)
            .ToListAsync();

    public void Remove(JobOrderFaultSparePart part) => _dbSet.Remove(part);
    public async Task<List<JobOrderFaultSparePart>> GetBillableByJobOrderIdAsync(int jobOrderId)
    => await WithDetails()
        .Where(p => p.JobOrderFault.JobOrderId == jobOrderId
            && p.JobOrderFault.FaultStatus != "Cancelled")
        .OrderBy(p => p.FaultPartId)
        .ToListAsync();
}