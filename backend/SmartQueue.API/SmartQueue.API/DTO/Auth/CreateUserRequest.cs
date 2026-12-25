using SmartQueue.API.Enum;
using System.ComponentModel.DataAnnotations;

namespace SmartQueue.API.DTO.Auth
{
    public class CreateUserRequest
    {
        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public required string Email { get; set; }

        [Required]
        [StringLength(128, MinimumLength = 8)]
        public required string Password { get; set; }

        [EnumDataType(typeof(UserRole))]
        public UserRole Role { get; set; }
    }
}