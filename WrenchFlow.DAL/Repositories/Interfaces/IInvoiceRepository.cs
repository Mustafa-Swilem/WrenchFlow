using WrenchFlow.DAL.Entities;

namespace WrenchFlow.DAL.Repositories.Interfaces;

public interface IInvoiceRepository : IGenericRepository<Invoice>
{
    Task<Invoice?> GetByIdWithDetailsAsync(int id);
    Task<Invoice?> GetByJobOrderIdWithDetailsAsync(int jobOrderId);
    Task<List<Invoice>> GetFilteredWithDetailsAsync(string? status);
    Task<bool> ExistsForJobOrderAsync(int jobOrderId);
}