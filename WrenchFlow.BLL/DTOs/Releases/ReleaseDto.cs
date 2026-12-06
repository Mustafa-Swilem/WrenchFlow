namespace WrenchFlow.BLL.DTOs.Releases;

public class ReleaseDto
{
    public int ReleaseId { get; set; }

    public int JobOrderId { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;

    public int ReleasedByUserId { get; set; }
    public string ReleasedByName { get; set; } = string.Empty;

    public DateTime ReleaseDate { get; set; }
    public string ReceivedByName { get; set; } = string.Empty;

    public bool HasAdminApproval { get; set; }
    public string? AdminApprovalReason { get; set; }
}