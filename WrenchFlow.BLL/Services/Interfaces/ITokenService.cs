using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Services.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}