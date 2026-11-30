using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.Users;

public class SetUserSpecializationsDto
{
    [Required]
    public List<SpecializationInputDto> Specializations { get; set; } = new();
}