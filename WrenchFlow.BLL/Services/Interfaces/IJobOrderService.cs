using WrenchFlow.BLL.DTOs.JobOrders;
using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface IJobOrderService
{
    Task<List<JobOrderDto>> GetAllAsync(JobOrderStatus? status, int? vehicleId, int? customerId);
    Task<JobOrderDto> GetByIdAsync(int id);
    Task<JobOrderDto> CreateAsync(CreateJobOrderDto dto, int receivedByUserId);
    Task<JobOrderDto> UpdateAsync(int id, UpdateJobOrderDto dto);
    Task<JobOrderDto> ChangeStatusAsync(int id, ChangeJobOrderStatusDto dto);
}