using WrenchFlow.BLL.DTOs.Releases;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface IReleaseService
{
    Task<List<ReleaseDto>> GetAllAsync();
    Task<ReleaseDto> GetByIdAsync(int id);
    Task<ReleaseDto> GetByJobOrderAsync(int jobOrderId);
    Task<ReleaseDto> CreateAsync(int jobOrderId, CreateReleaseDto dto, int releasedByUserId, bool isAdmin);
}