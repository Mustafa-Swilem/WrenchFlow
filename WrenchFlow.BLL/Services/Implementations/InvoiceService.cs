using WrenchFlow.BLL.DTOs.Invoices;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Exceptions;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoices;
    private readonly IJobOrderRepository _orders;
    private readonly IJobOrderFaultRepository _faults;
    private readonly IJobOrderFaultSparePartRepository _faultParts;

    public InvoiceService(
        IInvoiceRepository invoices,
        IJobOrderRepository orders,
        IJobOrderFaultRepository faults,
        IJobOrderFaultSparePartRepository faultParts)
    {
        _invoices = invoices;
        _orders = orders;
        _faults = faults;
        _faultParts = faultParts;
    }

    public async Task<List<InvoiceDto>> GetAllAsync(InvoiceStatus? status)
    {
        var list = await _invoices.GetFilteredWithDetailsAsync(status?.ToString());
        return list.Select(i => i.ToDto()).ToList();
    }

    public async Task<InvoiceDto> GetByIdAsync(int id)
    {
        var invoice = await _invoices.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Invoice {id} not found.");
        return invoice.ToDto();
    }

    public async Task<InvoiceDto> GetByJobOrderAsync(int jobOrderId)
    {
        var invoice = await _invoices.GetByJobOrderIdWithDetailsAsync(jobOrderId)
            ?? throw new NotFoundException($"No invoice for job order {jobOrderId}.");
        return invoice.ToDto();
    }

    public async Task<InvoiceDto> CreateAsync(int jobOrderId, CreateInvoiceDto dto)
    {
        var order = await _orders.GetByIdAsync(jobOrderId)
            ?? throw new NotFoundException($"Job order {jobOrderId} not found.");

        if (order.OrderStatus != nameof(JobOrderStatus.Completed))
            throw new BusinessRuleException("An invoice can only be issued for a completed job order.");

        if (await _invoices.ExistsForJobOrderAsync(jobOrderId))
            throw new BusinessRuleException("This job order already has an invoice.");

        var items = new List<InvoiceItem>();

        var faults = await _faults.GetByJobOrderIdAsync(jobOrderId);
        foreach (var fault in faults.Where(f => f.FaultStatus == nameof(FaultStatus.Completed)
                                                && f.LaborCost > 0))
        {
            items.Add(new InvoiceItem
            {
                Description = Truncate($"Labor: {fault.FaultDescription}", 200),
                Quantity = 1,
                UnitPrice = fault.LaborCost,
                TotalPrice = fault.LaborCost
            });
        }

        var parts = await _faultParts.GetBillableByJobOrderIdAsync(jobOrderId);
        foreach (var part in parts)
        {
            items.Add(new InvoiceItem
            {
                Description = Truncate($"Part: {part.SparePart.PartName}", 200),
                Quantity = part.Quantity,
                UnitPrice = part.UnitPrice,
                TotalPrice = part.TotalPrice
            });
        }

        if (items.Count == 0)
            throw new BusinessRuleException("There is nothing to bill on this job order.");

        var subtotal = items.Sum(i => i.TotalPrice);

        if (dto.Discount > subtotal)
            throw new BusinessRuleException("The discount cannot exceed the subtotal.");

        var tax = Math.Round((subtotal - dto.Discount) * dto.TaxRate / 100m, 2);

        var invoice = new Invoice
        {
            JobOrderId = jobOrderId,
            InvoiceNumber = $"INV-{jobOrderId:D6}",
            Subtotal = subtotal,
            Discount = dto.Discount,
            TaxRate = dto.TaxRate,
            Tax = tax,
            TotalAmount = subtotal - dto.Discount + tax,
            InvoiceStatus = nameof(InvoiceStatus.Unpaid),
            InvoiceItems = items
        };

        await _invoices.AddAsync(invoice);
        await _invoices.SaveChangesAsync();

        var saved = await _invoices.GetByIdWithDetailsAsync(invoice.InvoiceId);
        return saved!.ToDto();
    }

    private static string Truncate(string text, int max)
        => text.Length <= max ? text : text[..max];
}