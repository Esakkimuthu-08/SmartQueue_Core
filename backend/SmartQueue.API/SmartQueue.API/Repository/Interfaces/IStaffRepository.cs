using SmartQueue.API.Model;

namespace SmartQueue.API.Repository.Interfaces
{
    public interface IStaffRepository
    {
        Task CreateStaff(Staff staff);
    }
}
