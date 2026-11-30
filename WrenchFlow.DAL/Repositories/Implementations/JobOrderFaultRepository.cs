using Microsoft.EntityFrameworkCore;
using WrenchFlow.DAL.Data;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.DAL.Repositories.Implementations;

public class JobOrderFaultRepository : GenericRepository<JobOrderFault>, IJobOrderFaultRepository
{
    private static readonly string[] OpenStatuses = { "Pending", "InProgress" };

    public JobOrderFaultRepository(AppDbContext context) : base(context) { }

    private IQueryable<JobOrderFault> WithDetails()
        => _dbSet.Include(f => f.JobOrder).Include(f => f.RequiredSpecialization);

    public async Task<JobOrderFault?> GetByIdWithDetailsAsync(int id)
        => await WithDetails().FirstOrDefaultAsync(f => f.JobOrderFaultId == id);

    public async Task<List<JobOrderFault>> GetByJobOrderIdAsync(int jobOrderId)
        => await WithDetails()
            .Where(f => f.JobOrderId == jobOrderId)
            .OrderBy(f => f.JobOrderFaultId)
            .ToListAsync();

    public async Task<bool> HasOpenFaultsAsync(int jobOrderId)
        => await _dbSet.AnyAsync(f => f.JobOrderId == jobOrderId
            && OpenStatuses.Contains(f.FaultStatus));

    public async Task<List<JobOrderFault>> GetOpenFaultsAsync(int jobOrderId)
        => await _dbSet
            .Where(f => f.JobOrderId == jobOrderId && OpenStatuses.Contains(f.FaultStatus))
            .ToListAsync();
}