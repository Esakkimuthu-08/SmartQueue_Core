using SmartQueue.API.DTO.Auth;

namespace SmartQueue.API.Service.Interfaces
{
    public interface IAuthService
    {
        Task<(string AccessToken,
              string RefreshToken,DateTime RefreshExpiresAtUtc)> Login(LoginRequest request);

        Task<(string AccessToken,string RefreshToken,DateTime RefreshExpiresAtUtc)> Refresh(string refreshToken);
    }
}