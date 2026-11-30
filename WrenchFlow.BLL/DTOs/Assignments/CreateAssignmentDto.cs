using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.Assignments;

public class CreateAssignmentDto
{
    [Range(1, int.MaxValue)]
    public int AssignedUserId { get; set; }

    [Required, StringLength(50)]
    public string TaskType { get; set; } = string.Empty;
}