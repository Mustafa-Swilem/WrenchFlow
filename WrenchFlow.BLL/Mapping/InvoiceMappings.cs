using WrenchFlow.BLL.DTOs.Invoices;
using WrenchFlow.BLL.Enums;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class InvoiceMappings
{
    public static InvoiceDto ToDto(this Invoice invoice)
    {
        var paid = invoice.Payments
            .Where(p => p.PaymentStatus == nameof(PaymentStatus.Completed))
            .Sum(p => p.Amount);

        return new InvoiceDto
        {
            InvoiceId = invoice.InvoiceId,
            InvoiceNumber = invoice.InvoiceNumber,
            JobOrderId = invoice.JobOrderId,
            PlateNumber = invoice.JobOrder.Vehicle.PlateNumber,
            CustomerName =
                $"{invoice.JobOrder.Vehicle.Customer.Person.FirstName} {invoice.JobOrder.Vehicle.Customer.Person.LastName}",
            Subtotal = invoice.Subtotal,
            Discount = invoice.Discount,
            TaxRate = invoice.TaxRate,
            Tax = invoice.Tax,
            TotalAmount = invoice.TotalAmount,
            PaidAmount = paid,
            RemainingAmount = invoice.TotalAmount - paid,
            Status = Enum.Parse<InvoiceStatus>(invoice.InvoiceStatus),
            IssueDate = invoice.IssueDate,
            Items = invoice.InvoiceItems
                .OrderBy(i => i.InvoiceItemId)
                .Select(i => new InvoiceItemDto
                {
                    InvoiceItemId = i.InvoiceItemId,
                    Description = i.Description,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice
                }).ToList()
        };
    }
}