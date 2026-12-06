using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.Releases;

public class CreateReleaseDto
{
    [Required, StringLength(100)]
    public string ReceivedByName { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? AdminApprovalReason { get; set; }
}