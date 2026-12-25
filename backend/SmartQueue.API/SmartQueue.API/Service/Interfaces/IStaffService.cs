using SmartQueue.API.DTO.Staff;

namespace SmartQueue.API.Service.Interfaces
{
    public interface IStaffService
    {
        Task CreateStaff(CreateStaffRequest createStaffRequest);
    }
}
