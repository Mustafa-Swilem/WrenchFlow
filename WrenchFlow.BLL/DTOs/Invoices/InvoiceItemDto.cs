namespace WrenchFlow.BLL.DTOs.Invoices;

public class InvoiceItemDto
{
    public int InvoiceItemId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}