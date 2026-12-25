using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Model;
using SmartQueue.API.Model.Auth;

namespace SmartQueue.API.AppDbContext
{
    public class SmartQueueDbContext(
        DbContextOptions<SmartQueueDbContext> dbContextOptions
    ) : DbContext(dbContextOptions)
    {
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Staff> Staffs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>()
                .HasOne(u => u.Staff)
                .WithOne(s => s.User)
                .HasForeignKey<Staff>(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}