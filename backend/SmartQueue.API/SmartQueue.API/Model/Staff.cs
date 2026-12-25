using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Model.Auth;
using System.ComponentModel.DataAnnotations;

namespace SmartQueue.API.Model
{
    [Index(nameof(EmployeeCode), IsUnique = true)]
    public class Staff
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public required string FullName { get; set; }

        [MaxLength(30)]
        public required string EmployeeCode { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        public int UserId { get; set; }

        public AppUser User { get; set; } = null!;
    }
}
