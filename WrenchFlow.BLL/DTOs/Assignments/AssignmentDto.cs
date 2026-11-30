using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.DTOs.Assignments;

public class AssignmentDto
{
    public int AssignmentId { get; set; }

    public int JobOrderFaultId { get; set; }
    public int JobOrderId { get; set; }
    public string FaultDescription { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;

    public int AssignedUserId { get; set; }
    public string AssignedUserName { get; set; } = string.Empty;

    public int AssignedByUserId { get; set; }
    public string AssignedByName { get; set; } = string.Empty;

    public string TaskType { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public AssignmentStatus Status { get; set; }
}