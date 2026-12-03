using WrenchFlow.BLL.DTOs.Payments;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Exceptions;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _payments;
    private readonly IInvoiceRepository _invoices;

    public PaymentService(IPaymentRepository payments, IInvoiceRepository invoices)
    {
        _payments = payments;
        _invoices = invoices;
    }

    public async Task<List<PaymentDto>> GetByInvoiceAsync(int invoiceId)
    {
        _ = await _invoices.GetByIdAsync(invoiceId)
            ?? throw new NotFoundException($"Invoice {invoiceId} not found.");

        var list = await _payments.GetByInvoiceIdAsync(invoiceId);
        return list.Select(p => p.ToDto()).ToList();
    }

    public async Task<PaymentDto> GetByIdAsync(int id)
    {
        var payment = await _payments.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Payment {id} not found.");
        return payment.ToDto();
    }

    public async Task<PaymentDto> CreateAsync(int invoiceId, CreatePaymentDto dto)
    {
        var invoice = await _invoices.GetByIdAsync(invoiceId)
            ?? throw new NotFoundException($"Invoice {invoiceId} not found.");

        if (invoice.InvoiceStatus == nameof(InvoiceStatus.Paid))
            throw new BusinessRuleException("This invoice is already fully paid.");

        var amount = Math.Round(dto.Amount, 2);
        var paid = await _payments.GetPaidAmountAsync(invoiceId);
        var remaining = invoice.TotalAmount - paid;

        if (amount > remaining)
            throw new BusinessRuleException(
                $"The amount exceeds the remaining balance ({remaining}).");

        var payment = new Payment
        {
            InvoiceId = invoiceId,
            Amount = amount,
            PaymentMethod = dto.PaymentMethod!.Value.ToString(),
            PaymentType = dto.PaymentType!.Value.ToString(),
            PaymentStatus = nameof(PaymentStatus.Completed)
        };

        await _payments.AddAsync(payment);

        invoice.InvoiceStatus = paid + amount >= invoice.TotalAmount
            ? nameof(InvoiceStatus.Paid)
            : nameof(InvoiceStatus.PartiallyPaid);

        await _payments.SaveChangesAsync();

        var saved = await _payments.GetByIdWithDetailsAsync(payment.PaymentId);
        return saved!.ToDto();
    }
}