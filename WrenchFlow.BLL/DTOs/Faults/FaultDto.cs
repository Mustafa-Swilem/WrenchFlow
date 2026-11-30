using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.DTOs.Faults;

public class FaultDto
{
    public int JobOrderFaultId { get; set; }
    public int JobOrderId { get; set; }
    public string FaultDescription { get; set; } = string.Empty;
    public FaultSeverity Severity { get; set; }
    public int RequiredSpecializationId { get; set; }
    public string RequiredSpecializationName { get; set; } = string.Empty;
    public decimal LaborCost { get; set; }
    public FaultApprovalStatus ApprovalStatus { get; set; }
    public DateTime? DecisionDate { get; set; }
    public FaultStatus Status { get; set; }
}