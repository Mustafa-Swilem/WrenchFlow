using System.ComponentModel.DataAnnotations;
using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.DTOs.Faults;

public class DecideFaultDto
{
    [Required]
    public FaultApprovalStatus? Decision { get; set; }
}