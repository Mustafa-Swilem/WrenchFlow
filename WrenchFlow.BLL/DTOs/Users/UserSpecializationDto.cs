namespace WrenchFlow.BLL.DTOs.Users;

public class UserSpecializationDto
{
    public int SpecializationId { get; set; }
    public string SpecializationName { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}