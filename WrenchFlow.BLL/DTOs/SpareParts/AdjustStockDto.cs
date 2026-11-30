using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.SpareParts;

public class AdjustStockDto
{
    // موجب = استلام بضاعة، سالب = تسوية جرد أو خصم
    [Range(-1_000_000, 1_000_000)]
    public int QuantityChange { get; set; }
}