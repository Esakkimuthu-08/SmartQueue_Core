using SmartQueue.API.AppDbContext;
using SmartQueue.API.Model;
using SmartQueue.API.Repository.Interfaces;
using SmartQueue.API.Service.Interfaces;

namespace SmartQueue.API.Repository
{
    public class StaffRepository(SmartQueueDbContext smartQueueDbContext) : IStaffRepository
    {
        public async Task CreateStaff(Staff staff)
        {
            await smartQueueDbContext.AddAsync(staff);
            await smartQueueDbContext.SaveChangesAsync();
        }
    }
}
