using WrenchFlow.BLL.DTOs.Releases;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class ReleaseMappings
{
    public static ReleaseDto ToDto(this VehicleRelease r) => new()
    {
        ReleaseId = r.ReleaseId,
        JobOrderId = r.JobOrderId,
        PlateNumber = r.JobOrder.Vehicle.PlateNumber,
        CustomerName =
            $"{r.JobOrder.Vehicle.Customer.Person.FirstName} {r.JobOrder.Vehicle.Customer.Person.LastName}",
        ReleasedByUserId = r.ReleasedByUserId,
        ReleasedByName = $"{r.ReleasedByUser.Person.FirstName} {r.ReleasedByUser.Person.LastName}",
        ReleaseDate = r.ReleaseDate,
        ReceivedByName = r.ReceivedByName,
        HasAdminApproval = r.HasAdminApproval,
        AdminApprovalReason = r.AdminApprovalReason
    };
}