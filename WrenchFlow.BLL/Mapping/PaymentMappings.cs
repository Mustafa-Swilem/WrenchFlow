using WrenchFlow.BLL.DTOs.Payments;
using WrenchFlow.BLL.Enums;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class PaymentMappings
{
    public static PaymentDto ToDto(this Payment p) => new()
    {
        PaymentId = p.PaymentId,
        InvoiceId = p.InvoiceId,
        InvoiceNumber = p.Invoice.InvoiceNumber,
        Amount = p.Amount,
        PaymentMethod = Enum.Parse<PaymentMethod>(p.PaymentMethod),
        PaymentType = Enum.Parse<PaymentType>(p.PaymentType),
        PaymentDate = p.PaymentDate,
        Status = Enum.Parse<PaymentStatus>(p.PaymentStatus)
    };
}