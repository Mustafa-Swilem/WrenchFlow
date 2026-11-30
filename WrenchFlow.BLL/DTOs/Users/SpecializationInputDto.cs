using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.Users;

public class SpecializationInputDto
{
    [Range(1, int.MaxValue)]
    public int SpecializationId { get; set; }

    public bool IsPrimary { get; set; }
}