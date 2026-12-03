using WrenchFlow.BLL.DTOs.FaultParts;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class FaultPartMappings
{
    public static FaultPartDto ToDto(this JobOrderFaultSparePart p) => new()
    {
        FaultPartId = p.FaultPartId,
        JobOrderFaultId = p.JobOrderFaultId,
        SparePartId = p.SparePartId,
        PartCode = p.SparePart.PartCode,
        PartName = p.SparePart.PartName,
        Quantity = p.Quantity,
        UnitPrice = p.UnitPrice,
        TotalPrice = p.TotalPrice,
        WarrantyMonths = p.WarrantyMonths
    };
}