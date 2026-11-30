using WrenchFlow.DAL.Entities;

namespace WrenchFlow.DAL.Repositories.Interfaces;

public interface IJobOrderRepository : IGenericRepository<JobOrder>
{
    Task<JobOrder?> GetByIdWithDetailsAsync(int id);
    Task<List<JobOrder>> GetFilteredWithDetailsAsync(string? status, int? vehicleId, int? customerId);
    Task<bool> VehicleHasOrderWithStatusAsync(int vehicleId, string[] statuses);
}