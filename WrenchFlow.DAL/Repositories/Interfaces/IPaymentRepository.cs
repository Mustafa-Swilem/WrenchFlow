using WrenchFlow.DAL.Entities;

namespace WrenchFlow.DAL.Repositories.Interfaces;

public interface IPaymentRepository : IGenericRepository<Payment>
{
    Task<Payment?> GetByIdWithDetailsAsync(int id);
    Task<List<Payment>> GetByInvoiceIdAsync(int invoiceId);
    Task<decimal> GetPaidAmountAsync(int invoiceId);
}