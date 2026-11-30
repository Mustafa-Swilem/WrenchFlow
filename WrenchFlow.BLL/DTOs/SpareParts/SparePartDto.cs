namespace WrenchFlow.BLL.DTOs.SpareParts;

public class SparePartDto
{
    public int SparePartId { get; set; }
    public string PartCode { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public int QuantityInStock { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int DefaultWarrantyMonths { get; set; }
}