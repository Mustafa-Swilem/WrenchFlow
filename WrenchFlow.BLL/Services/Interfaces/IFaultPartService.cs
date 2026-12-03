using WrenchFlow.BLL.DTOs.FaultParts;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface IFaultPartService
{
    Task<List<FaultPartDto>> GetByFaultAsync(int faultId);
    Task<FaultPartDto> CreateAsync(int faultId, CreateFaultPartDto dto);
    Task DeleteAsync(int id);
}