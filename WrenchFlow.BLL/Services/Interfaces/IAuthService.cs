using WrenchFlow.BLL.DTOs.Auth;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginDto dto);
}