using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.Invoices;

public class CreateInvoiceDto
{
    [Range(0, 1_000_000_000)]
    public decimal Discount { get; set; }

    [Range(0, 100)]
    public decimal TaxRate { get; set; }
}