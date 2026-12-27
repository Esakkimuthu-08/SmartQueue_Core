using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Model;
using SmartQueue.API.Model.Auth;
using SmartQueue.API.Model.SmartQueue.API.Model.Auth;

namespace SmartQueue.API.AppDbContext
{
    public class SmartQueueDbContext(DbContextOptions<SmartQueueDbContext> dbContextOptions) : DbContext(dbContextOptions)
    {
  
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>()
                .HasOne(u => u.Staff)
                .WithOne(s => s.User)   
                .HasForeignKey<Staff>(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RefreshToken>().HasKey(r => r.Id);

            modelBuilder.Entity<RefreshToken>()
                .Property(r => r.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<AppUser>()
                .HasMany(u => u.RefreshTokens)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}