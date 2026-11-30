using System.ComponentModel.DataAnnotations;
using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.DTOs.Faults;

public class ChangeFaultStatusDto
{
    [Required]
    public FaultStatus? Status { get; set; }
}