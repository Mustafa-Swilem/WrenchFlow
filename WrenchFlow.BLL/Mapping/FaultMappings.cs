using WrenchFlow.BLL.DTOs.Faults;
using WrenchFlow.BLL.Enums;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class FaultMappings
{
    public static FaultDto ToDto(this JobOrderFault fault) => new()
    {
        JobOrderFaultId = fault.JobOrderFaultId,
        JobOrderId = fault.JobOrderId,
        FaultDescription = fault.FaultDescription,
        Severity = Enum.Parse<FaultSeverity>(fault.Severity),
        RequiredSpecializationId = fault.RequiredSpecializationId,
        RequiredSpecializationName = fault.RequiredSpecialization.SpecializationName,
        LaborCost = fault.LaborCost,
        ApprovalStatus = (FaultApprovalStatus)fault.ApprovalStatus,
        DecisionDate = fault.DecisionDate,
        Status = Enum.Parse<FaultStatus>(fault.FaultStatus)
    };
}