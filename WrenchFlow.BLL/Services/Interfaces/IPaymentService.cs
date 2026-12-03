using WrenchFlow.BLL.DTOs.Payments;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface IPaymentService
{
    Task<List<PaymentDto>> GetByInvoiceAsync(int invoiceId);
    Task<PaymentDto> GetByIdAsync(int id);
    Task<PaymentDto> CreateAsync(int invoiceId, CreatePaymentDto dto);
}