using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.SpareParts;

public class CreateSparePartDto
{
    [Required, StringLength(50)]
    public string PartCode { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string PartName { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int QuantityInStock { get; set; }

    [Range(0, 1_000_000_000)]
    public decimal PurchasePrice { get; set; }

    [Range(0, 1_000_000_000)]
    public decimal SellingPrice { get; set; }

    [Range(0, 120)]
    public int DefaultWarrantyMonths { get; set; }
}