using BirthdayReminder.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BirthdayReminder.Api.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Friend> Friends => Set<Friend>();
    public DbSet<GiftItem> GiftItems => Set<GiftItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Friend>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.Name).IsRequired().HasMaxLength(200);

            entity.HasOne(f => f.User)
                  .WithMany(u => u.Friends)
                  .HasForeignKey(f => f.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(f => f.Gifts)
                  .WithOne(g => g.Friend)
                  .HasForeignKey(g => g.FriendId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<GiftItem>(entity =>
        {
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Name).IsRequired().HasMaxLength(300);
            entity.Property(g => g.EstimatedValue).HasColumnType("numeric(18,2)");
            entity.Property(g => g.Direction).HasConversion<string>();
        });
    }
}
