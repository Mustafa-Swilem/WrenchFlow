using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.DTOs.Invoices;

public class InvoiceDto
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;

    public int JobOrderId { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal Tax { get; set; }
    public decimal TotalAmount { get; set; }

    public InvoiceStatus Status { get; set; }
    public DateTime IssueDate { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }

    public List<InvoiceItemDto> Items { get; set; } = new();
}