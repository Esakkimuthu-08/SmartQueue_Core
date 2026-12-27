using SmartQueue.API.Model.Auth;

namespace SmartQueue.API.Service.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(
     AppUser user,
     DateTime? sessionExpiry = null);

        string GenerateRefreshToken();

        string HashRefreshToken(string refreshToken);
    }
}
