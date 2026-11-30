using WrenchFlow.DAL.Entities;

namespace WrenchFlow.DAL.Repositories.Interfaces;

public interface IJobOrderFaultRepository : IGenericRepository<JobOrderFault>
{
    Task<JobOrderFault?> GetByIdWithDetailsAsync(int id);
    Task<List<JobOrderFault>> GetByJobOrderIdAsync(int jobOrderId);
    Task<bool> HasOpenFaultsAsync(int jobOrderId);
    Task<List<JobOrderFault>> GetOpenFaultsAsync(int jobOrderId);
}