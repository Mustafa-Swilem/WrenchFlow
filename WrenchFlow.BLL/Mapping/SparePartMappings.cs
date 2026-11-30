using WrenchFlow.BLL.DTOs.SpareParts;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class SparePartMappings
{
    public static SparePartDto ToDto(this SparePart part) => new()
    {
        SparePartId = part.SparePartId,
        PartCode = part.PartCode,
        PartName = part.PartName,
        QuantityInStock = part.QuantityInStock,
        PurchasePrice = part.PurchasePrice,
        SellingPrice = part.SellingPrice,
        DefaultWarrantyMonths = part.DefaultWarrantyMonths
    };

    public static SparePart ToEntity(this CreateSparePartDto dto) => new()
    {
        PartCode = dto.PartCode.Trim(),
        PartName = dto.PartName.Trim(),
        QuantityInStock = dto.QuantityInStock,
        PurchasePrice = dto.PurchasePrice,
        SellingPrice = dto.SellingPrice,
        DefaultWarrantyMonths = dto.DefaultWarrantyMonths
    };

    public static void ApplyTo(this UpdateSparePartDto dto, SparePart part)
    {
        part.PartCode = dto.PartCode.Trim();
        part.PartName = dto.PartName.Trim();
        part.PurchasePrice = dto.PurchasePrice;
        part.SellingPrice = dto.SellingPrice;
        part.DefaultWarrantyMonths = dto.DefaultWarrantyMonths;
    }
}