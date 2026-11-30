using WrenchFlow.BLL.DTOs.Faults;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface IFaultService
{
    Task<List<FaultDto>> GetByJobOrderAsync(int jobOrderId);
    Task<FaultDto> GetByIdAsync(int id);
    Task<FaultDto> CreateAsync(int jobOrderId, CreateFaultDto dto);
    Task<FaultDto> UpdateAsync(int id, UpdateFaultDto dto);
    Task<FaultDto> DecideAsync(int id, DecideFaultDto dto);
    Task<FaultDto> ChangeStatusAsync(int id, ChangeFaultStatusDto dto);
}