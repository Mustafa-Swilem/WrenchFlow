using Microsoft.EntityFrameworkCore;
using WrenchFlow.DAL.Data;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.DAL.Repositories.Implementations;

public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(AppDbContext context) : base(context) { }

    public async Task<Payment?> GetByIdWithDetailsAsync(int id)
        => await _dbSet.Include(p => p.Invoice).FirstOrDefaultAsync(p => p.PaymentId == id);

    public async Task<List<Payment>> GetByInvoiceIdAsync(int invoiceId)
        => await _dbSet
            .Include(p => p.Invoice)
            .Where(p => p.InvoiceId == invoiceId)
            .OrderBy(p => p.PaymentId)
            .ToListAsync();

    public async Task<decimal> GetPaidAmountAsync(int invoiceId)
        => await _dbSet
            .Where(p => p.InvoiceId == invoiceId && p.PaymentStatus == "Completed")
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;
}