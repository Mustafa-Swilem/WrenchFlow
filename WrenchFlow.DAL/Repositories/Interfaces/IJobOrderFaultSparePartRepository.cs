using WrenchFlow.DAL.Entities;

namespace WrenchFlow.DAL.Repositories.Interfaces;

public interface IJobOrderFaultSparePartRepository : IGenericRepository<JobOrderFaultSparePart>
{
    Task<JobOrderFaultSparePart?> GetByIdWithDetailsAsync(int id);
    Task<List<JobOrderFaultSparePart>> GetByFaultIdAsync(int faultId);
    void Remove(JobOrderFaultSparePart part);
    Task<List<JobOrderFaultSparePart>> GetBillableByJobOrderIdAsync(int jobOrderId);
}