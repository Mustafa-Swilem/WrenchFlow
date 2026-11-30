using WrenchFlow.BLL.DTOs.SpareParts;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface ISparePartService
{
    Task<List<SparePartDto>> GetAllAsync(string? search);
    Task<SparePartDto> GetByIdAsync(int id);
    Task<SparePartDto> CreateAsync(CreateSparePartDto dto);
    Task<SparePartDto> UpdateAsync(int id, UpdateSparePartDto dto);
    Task<SparePartDto> AdjustStockAsync(int id, AdjustStockDto dto);
}