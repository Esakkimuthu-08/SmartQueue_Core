using Microsoft.EntityFrameworkCore;
using SmartQueue.API.AppDbContext;
using SmartQueue.API.Model.Auth;
using SmartQueue.API.Repository.Interfaces;

namespace SmartQueue.API.Repository
{
    public class AuthRepository(
        SmartQueueDbContext smartQueueDbContext
    ) : IAuthRepository
    {
        public async Task<AppUser?> GetByEmail(string email)
        {
            return await smartQueueDbContext.AppUsers
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}