using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Enum;
using System.ComponentModel.DataAnnotations;

namespace SmartQueue.API.Model.Auth
{
    [Index(nameof(Email), IsUnique = true)]
    public class AppUser
    {
        public int Id { get; set; }

        [MaxLength(256)]
        public required string Email { get; set; }

        public required string PasswordHash { get; set; }

        public required UserRole Role { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Staff? Staff { get; set; }

    }
}