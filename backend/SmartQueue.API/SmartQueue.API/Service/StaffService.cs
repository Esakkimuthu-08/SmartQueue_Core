using Azure.Core;
using Microsoft.AspNetCore.Identity;
using SmartQueue.API.DTO.Staff;
using SmartQueue.API.Model;
using SmartQueue.API.Model.Auth;
using SmartQueue.API.Repository;
using SmartQueue.API.Repository.Interfaces;
using SmartQueue.API.Service.Interfaces;

namespace SmartQueue.API.Service
{
    public class StaffService(IStaffRepository staffRespository , IPasswordHasher<AppUser> passwordHasher) : IStaffService
    {
        public async Task CreateStaff(CreateStaffRequest createStaffRequest)
        {
            AppUser user = new()
            {
                Email = createStaffRequest.Email.Trim().ToLowerInvariant(),
                PasswordHash = string.Empty,
                Role = createStaffRequest.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                createStaffRequest.Password
            );

            Staff staff = new()
            {
                FullName = createStaffRequest.FullName,
                EmployeeCode = createStaffRequest.EmployeeCode.Trim().ToUpperInvariant(),
                PhoneNumber = createStaffRequest.PhoneNumber,
                User = user
            };

            await staffRespository.CreateStaff(staff);
        }
    }
}

