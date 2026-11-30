using WrenchFlow.BLL.DTOs.Assignments;
using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface IAssignmentService
{
    Task<List<AssignmentDto>> GetByFaultAsync(int faultId);
    Task<List<AssignmentDto>> GetMyAsync(int userId, AssignmentStatus? status);
    Task<AssignmentDto> GetByIdAsync(int id, int? restrictToUserId);
    Task<AssignmentDto> CreateAsync(int faultId, CreateAssignmentDto dto, int assignedByUserId);
    Task<AssignmentDto> CompleteAsync(int id, int currentUserId);
    Task<AssignmentDto> CancelAsync(int id);
}