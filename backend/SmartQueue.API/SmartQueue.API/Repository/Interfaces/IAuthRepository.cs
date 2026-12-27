using SmartQueue.API.Model.Auth;

namespace SmartQueue.API.Repository.Interfaces
{
    public interface IAuthRepository
    {
        Task<AppUser?> GetByEmail(string email);
    }
}