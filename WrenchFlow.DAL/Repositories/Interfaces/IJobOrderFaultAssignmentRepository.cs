using WrenchFlow.DAL.Entities;

namespace WrenchFlow.DAL.Repositories.Interfaces;

public interface IJobOrderFaultAssignmentRepository : IGenericRepository<JobOrderFaultAssignment>
{
    Task<JobOrderFaultAssignment?> GetByIdWithDetailsAsync(int id);
    Task<List<JobOrderFaultAssignment>> GetByFaultIdWithDetailsAsync(int faultId);
    Task<List<JobOrderFaultAssignment>> GetByTechnicianAsync(int userId, string? status);

    Task<List<JobOrderFaultAssignment>> GetAllByFaultIdAsync(int faultId);
    Task<List<JobOrderFaultAssignment>> GetActiveByFaultIdAsync(int faultId);
    Task<List<JobOrderFaultAssignment>> GetActiveByJobOrderIdAsync(int jobOrderId);

    Task<bool> TechnicianHasActiveAssignmentAsync(int faultId, int userId);
    Task<bool> UserIsActiveAsync(int userId);
    Task<bool> UserHasSpecializationAsync(int userId, int specializationId);
}