namespace SmartQueue.API.Model
{
    using global::SmartQueue.API.Model.Auth;
    using Microsoft.EntityFrameworkCore;
    using System.ComponentModel.DataAnnotations;

    namespace SmartQueue.API.Model.Auth
    {
        [Index(nameof(TokenHash), IsUnique = true)]
        [Index(nameof(SessionId))]
        public class RefreshToken
        {
            public int Id { get; set; }

            [MaxLength(64)]
            public required string TokenHash { get; set; }

            public Guid SessionId { get; set; }

            public DateTime CreatedAtUtc { get; set; }

            public DateTime ExpiresAtUtc { get; set; }

            public DateTime? UsedAtUtc { get; set; }

            public DateTime? RevokedAtUtc { get; set; }

            [Timestamp]
            public byte[] RowVersion { get; set; } = null!;

            public int UserId { get; set; }

            public AppUser User { get; set; } = null!;
        }
    }
}
