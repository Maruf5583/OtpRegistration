using Microsoft.EntityFrameworkCore;
using OtpRegistration.Web.Models.Entities;
using System.Reflection.Emit;

namespace OtpRegistration.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<OtpRecord> OtpRecords => Set<OtpRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.PhoneNumber).IsUnique();
        });

        modelBuilder.Entity<OtpRecord>(entity =>
        {
            entity.HasOne(o => o.User)
                  .WithMany(u => u.OtpRecords)
                  .HasForeignKey(o => o.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}