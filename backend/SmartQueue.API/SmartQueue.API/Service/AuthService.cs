using Microsoft.AspNetCore.Identity;
using SmartQueue.API.Constants;
using SmartQueue.API.DTO.Auth;
using SmartQueue.API.Exceptions;
using SmartQueue.API.Model.Auth;
using SmartQueue.API.Model.SmartQueue.API.Model.Auth;
using SmartQueue.API.Repository.Interfaces;
using SmartQueue.API.Service.Interfaces;

namespace SmartQueue.API.Service
{
    public class AuthService(IAuthRepository authRepository,ITokenService tokenService,IPasswordHasher<AppUser> passwordHasher,
        IRefreshTokenRepository refreshTokenRepository
    ) : IAuthService
    {
        public async Task<(string AccessToken,string RefreshToken,DateTime RefreshExpiresAtUtc)> Login(LoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var user = await authRepository.GetByEmail(email);

            if (user == null || !user.IsActive)
            {
                throw new AppException(ErrorConstant.Unauthorized,401);
            }

            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                throw new AppException(ErrorConstant.Unauthorized, 401);
            }

            
            var accessToken = tokenService.CreateToken(user);

            var refreshToken = tokenService.GenerateRefreshToken();

            var now = DateTime.UtcNow;
            var expiresAt = now.AddHours(8);

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                SessionId = Guid.NewGuid(),
                TokenHash = tokenService.HashRefreshToken(refreshToken),
                CreatedAtUtc = now,
                ExpiresAtUtc = expiresAt
            };

            await refreshTokenRepository.AddAsync(refreshTokenEntity);

            return (accessToken, refreshToken, expiresAt);
        }

        public async Task<(string AccessToken,string RefreshToken,DateTime RefreshExpiresAtUtc)> Refresh(string refreshToken)
        {
            var tokenHash = tokenService.HashRefreshToken(refreshToken);

            var storedToken = await refreshTokenRepository
                .GetByHashAsync(tokenHash);

            if (storedToken == null)
            {
                throw new AppException("Invalid refresh token", 401);
            }

            if (storedToken.UsedAtUtc != null)
            {
                await refreshTokenRepository
                    .RevokeSessionAsync(storedToken.SessionId);

                throw new AppException("Session expired", 401);
            }

            var now = DateTime.UtcNow;

            if (storedToken.ExpiresAtUtc <= now ||
                storedToken.RevokedAtUtc != null ||
                !storedToken.User.IsActive)
            {
                throw new AppException("Invalid refresh token", 401);
            }

            var newRefreshToken = tokenService.GenerateRefreshToken();

            var sessionExpiry = DateTime.SpecifyKind(
                storedToken.ExpiresAtUtc,
                DateTimeKind.Utc);

            var newAccessToken = tokenService.CreateToken(
                storedToken.User, sessionExpiry);

            var newTokenEntity = new RefreshToken
            {
                UserId = storedToken.UserId,
                SessionId = storedToken.SessionId,

                TokenHash = tokenService.HashRefreshToken(
                    newRefreshToken),

                CreatedAtUtc = now,
                ExpiresAtUtc = sessionExpiry
            };

            var rotated = await refreshTokenRepository
                .RotateAsync(storedToken, newTokenEntity);

            if (!rotated)
            {
                await refreshTokenRepository
                    .RevokeSessionAsync(storedToken.SessionId);

                throw new AppException("Session expired", 401);
            }

            return (newAccessToken, newRefreshToken, sessionExpiry);
        }

    }
}