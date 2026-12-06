using WrenchFlow.DAL.Entities;

namespace WrenchFlow.DAL.Repositories.Interfaces;

public interface IVehicleReleaseRepository : IGenericRepository<VehicleRelease>
{
    Task<VehicleRelease?> GetByIdWithDetailsAsync(int id);
    Task<VehicleRelease?> GetByJobOrderIdWithDetailsAsync(int jobOrderId);
    Task<List<VehicleRelease>> GetAllWithDetailsAsync();
    Task<bool> ExistsForJobOrderAsync(int jobOrderId);
}