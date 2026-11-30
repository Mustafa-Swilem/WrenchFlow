using Microsoft.EntityFrameworkCore;
using WrenchFlow.DAL.Data;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.DAL.Repositories.Implementations;

public class JobOrderFaultAssignmentRepository
    : GenericRepository<JobOrderFaultAssignment>, IJobOrderFaultAssignmentRepository
{
    private const string InProgress = "InProgress";

    public JobOrderFaultAssignmentRepository(AppDbContext context) : base(context) { }

    private IQueryable<JobOrderFaultAssignment> WithDetails()
        => _dbSet
            .Include(a => a.JobOrderFault).ThenInclude(f => f.JobOrder).ThenInclude(o => o.Vehicle)
            .Include(a => a.AssignedUser).ThenInclude(u => u.Person)
            .Include(a => a.AssignedByUser).ThenInclude(u => u.Person);

    public async Task<JobOrderFaultAssignment?> GetByIdWithDetailsAsync(int id)
        => await WithDetails().FirstOrDefaultAsync(a => a.AssignmentId == id);

    public async Task<List<JobOrderFaultAssignment>> GetByFaultIdWithDetailsAsync(int faultId)
        => await WithDetails()
            .Where(a => a.JobOrderFaultId == faultId)
            .OrderBy(a => a.AssignmentId)
            .ToListAsync();

    public async Task<List<JobOrderFaultAssignment>> GetByTechnicianAsync(int userId, string? status)
    {
        var query = WithDetails().Where(a => a.AssignedUserId == userId);

        if (status != null)
            query = query.Where(a => a.AssignmentStatus == status);

        return await query.OrderByDescending(a => a.AssignedDate).ToListAsync();
    }

    public async Task<List<JobOrderFaultAssignment>> GetAllByFaultIdAsync(int faultId)
        => await _dbSet.Where(a => a.JobOrderFaultId == faultId).ToListAsync();

    public async Task<List<JobOrderFaultAssignment>> GetActiveByFaultIdAsync(int faultId)
        => await _dbSet
            .Where(a => a.JobOrderFaultId == faultId && a.AssignmentStatus == InProgress)
            .ToListAsync();

    public async Task<List<JobOrderFaultAssignment>> GetActiveByJobOrderIdAsync(int jobOrderId)
        => await _dbSet
            .Where(a => a.JobOrderFault.JobOrderId == jobOrderId && a.AssignmentStatus == InProgress)
            .ToListAsync();

    public async Task<bool> TechnicianHasActiveAssignmentAsync(int faultId, int userId)
        => await _dbSet.AnyAsync(a => a.JobOrderFaultId == faultId
            && a.AssignedUserId == userId && a.AssignmentStatus == InProgress);

    public async Task<bool> UserIsActiveAsync(int userId)
        => await _context.Set<User>().AnyAsync(u => u.UserId == userId && u.IsActive);

    public async Task<bool> UserHasSpecializationAsync(int userId, int specializationId)
        => await _context.Set<UserSpecialization>()
            .AnyAsync(us => us.UserId == userId && us.SpecializationId == specializationId);
}