using System.ComponentModel.DataAnnotations;
using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.DTOs.Faults;

public class CreateFaultDto
{
    [Required, StringLength(4000)]
    public string FaultDescription { get; set; } = string.Empty;

    [Required]
    public FaultSeverity? Severity { get; set; }

    [Range(1, int.MaxValue)]
    public int RequiredSpecializationId { get; set; }

    [Range(0, 1_000_000_000)]
    public decimal LaborCost { get; set; }
}