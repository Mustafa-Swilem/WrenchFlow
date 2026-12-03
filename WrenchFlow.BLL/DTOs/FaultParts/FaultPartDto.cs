namespace WrenchFlow.BLL.DTOs.FaultParts;

public class FaultPartDto
{
    public int FaultPartId { get; set; }
    public int JobOrderFaultId { get; set; }
    public int SparePartId { get; set; }
    public string PartCode { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public int WarrantyMonths { get; set; }
}