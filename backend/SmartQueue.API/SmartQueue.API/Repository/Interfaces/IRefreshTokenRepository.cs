using SmartQueue.API.Model.SmartQueue.API.Model.Auth;

namespace SmartQueue.API.Repository.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken refreshToken);

        Task<RefreshToken?> GetByHashAsync(string tokenHash);
        Task<bool> RotateAsync(
        RefreshToken oldToken,
        RefreshToken newToken);

        Task RevokeSessionAsync(Guid sessionId);
    }
}
