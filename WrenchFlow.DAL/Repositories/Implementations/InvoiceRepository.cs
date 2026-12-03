using Microsoft.EntityFrameworkCore;
using WrenchFlow.DAL.Data;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.DAL.Repositories.Implementations;

public class InvoiceRepository : GenericRepository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(AppDbContext context) : base(context) { }

    private IQueryable<Invoice> WithDetails()
        => _dbSet
            .Include(i => i.InvoiceItems)
            .Include(i => i.Payments)
            .Include(i => i.JobOrder).ThenInclude(o => o.Vehicle)
                .ThenInclude(v => v.Customer).ThenInclude(c => c.Person);

    public async Task<Invoice?> GetByIdWithDetailsAsync(int id)
        => await WithDetails().FirstOrDefaultAsync(i => i.InvoiceId == id);

    public async Task<Invoice?> GetByJobOrderIdWithDetailsAsync(int jobOrderId)
        => await WithDetails().FirstOrDefaultAsync(i => i.JobOrderId == jobOrderId);

    public async Task<List<Invoice>> GetFilteredWithDetailsAsync(string? status)
    {
        var query = WithDetails();

        if (status != null)
            query = query.Where(i => i.InvoiceStatus == status);

        return await query.OrderByDescending(i => i.IssueDate).ToListAsync();
    }

    public async Task<bool> ExistsForJobOrderAsync(int jobOrderId)
        => await _dbSet.AnyAsync(i => i.JobOrderId == jobOrderId);
}