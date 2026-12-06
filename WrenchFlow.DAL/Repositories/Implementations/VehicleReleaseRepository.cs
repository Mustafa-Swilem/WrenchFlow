using Microsoft.EntityFrameworkCore;
using WrenchFlow.DAL.Data;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.DAL.Repositories.Implementations;

public class VehicleReleaseRepository : GenericRepository<VehicleRelease>, IVehicleReleaseRepository
{
    public VehicleReleaseRepository(AppDbContext context) : base(context) { }

    private IQueryable<VehicleRelease> WithDetails()
        => _dbSet
            .Include(r => r.JobOrder).ThenInclude(o => o.Vehicle)
                .ThenInclude(v => v.Customer).ThenInclude(c => c.Person)
            .Include(r => r.ReleasedByUser).ThenInclude(u => u.Person);

    public async Task<VehicleRelease?> GetByIdWithDetailsAsync(int id)
        => await WithDetails().FirstOrDefaultAsync(r => r.ReleaseId == id);

    public async Task<VehicleRelease?> GetByJobOrderIdWithDetailsAsync(int jobOrderId)
        => await WithDetails().FirstOrDefaultAsync(r => r.JobOrderId == jobOrderId);

    public async Task<List<VehicleRelease>> GetAllWithDetailsAsync()
        => await WithDetails().OrderByDescending(r => r.ReleaseDate).ToListAsync();

    public async Task<bool> ExistsForJobOrderAsync(int jobOrderId)
        => await _dbSet.AnyAsync(r => r.JobOrderId == jobOrderId);
}