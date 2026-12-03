using WrenchFlow.BLL.DTOs.Invoices;
using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface IInvoiceService
{
    Task<List<InvoiceDto>> GetAllAsync(InvoiceStatus? status);
    Task<InvoiceDto> GetByIdAsync(int id);
    Task<InvoiceDto> GetByJobOrderAsync(int jobOrderId);
    Task<InvoiceDto> CreateAsync(int jobOrderId, CreateInvoiceDto dto);
}