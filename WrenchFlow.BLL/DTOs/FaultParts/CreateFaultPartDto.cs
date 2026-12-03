using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.FaultParts;

public class CreateFaultPartDto
{
    [Range(1, int.MaxValue)]
    public int SparePartId { get; set; }

    [Range(1, 10000)]
    public int Quantity { get; set; }

    [Range(0, 120)]
    public int? WarrantyMonths { get; set; }
}