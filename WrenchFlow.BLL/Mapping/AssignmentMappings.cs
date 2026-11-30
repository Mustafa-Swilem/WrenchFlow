using WrenchFlow.BLL.DTOs.Assignments;
using WrenchFlow.BLL.Enums;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class AssignmentMappings
{
    public static AssignmentDto ToDto(this JobOrderFaultAssignment a) => new()
    {
        AssignmentId = a.AssignmentId,
        JobOrderFaultId = a.JobOrderFaultId,
        JobOrderId = a.JobOrderFault.JobOrderId,
        FaultDescription = a.JobOrderFault.FaultDescription,
        PlateNumber = a.JobOrderFault.JobOrder.Vehicle.PlateNumber,
        AssignedUserId = a.AssignedUserId,
        AssignedUserName = $"{a.AssignedUser.Person.FirstName} {a.AssignedUser.Person.LastName}",
        AssignedByUserId = a.AssignedByUserId,
        AssignedByName = $"{a.AssignedByUser.Person.FirstName} {a.AssignedByUser.Person.LastName}",
        TaskType = a.TaskType,
        AssignedDate = a.AssignedDate,
        Status = Enum.Parse<AssignmentStatus>(a.AssignmentStatus)
    };
}