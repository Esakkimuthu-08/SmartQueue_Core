using SmartQueue.API.Enum;
using System.ComponentModel.DataAnnotations;

namespace SmartQueue.API.DTO.Staff
{
    public class CreateStaffRequest
    {
        [Required, EmailAddress, MaxLength(256)]
        public required string Email { get; set; }

        [Required, StringLength(128, MinimumLength = 8)]
        public required string Password { get; set; }

        [EnumDataType(typeof(UserRole))]
        public UserRole Role { get; set; }

        [Required, MaxLength(100)]
        public required string FullName { get; set; }

        [Required, MaxLength(30)]
        public required string EmployeeCode { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }
    }
}