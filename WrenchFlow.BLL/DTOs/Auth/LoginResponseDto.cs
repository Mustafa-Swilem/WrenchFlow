using WrenchFlow.BLL.DTOs.Users;

namespace WrenchFlow.BLL.DTOs.Auth;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public UserDto User { get; set; } = new();
}