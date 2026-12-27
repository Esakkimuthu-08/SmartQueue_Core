using Microsoft.EntityFrameworkCore;
using SmartQueue.API.AppDbContext;
using SmartQueue.API.Model.Auth;
using SmartQueue.API.Model.SmartQueue.API.Model.Auth;
using SmartQueue.API.Repository.Interfaces;

namespace SmartQueue.API.Repository
{
    public class RefreshTokenRepository(SmartQueueDbContext smartQueueDbContext) : IRefreshTokenRepository
    {
        public async Task AddAsync(RefreshToken refreshToken)
        {
            await smartQueueDbContext.RefreshTokens.AddAsync(refreshToken);

            await smartQueueDbContext.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByHashAsync(string tokenHash)
        {
            return await smartQueueDbContext.RefreshTokens
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.TokenHash == tokenHash);
        }

        public async Task<bool> RotateAsync(RefreshToken oldToken, RefreshToken newToken)
        {
            oldToken.UsedAtUtc = DateTime.UtcNow;

            smartQueueDbContext.RefreshTokens.Add(newToken);

            try
            {
                await smartQueueDbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task RevokeSessionAsync(Guid sessionId)
        {
            await smartQueueDbContext.RefreshTokens
                .Where(r => r.SessionId == sessionId &&
                            r.RevokedAtUtc == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(r => r.RevokedAtUtc, DateTime.UtcNow));
        }
    }
}